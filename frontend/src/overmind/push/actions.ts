import { Context } from '~/overmind'
import { PushKeyDto } from '~/types/data'
import { tryOrNotify } from '~/utils'
import { deleteJson, getJson, putJson } from '~/utils/ajax'

const saveSubscription = (subscription: PushSubscription) => putJson('/api/push/subscription', subscription.toJSON())

/** Finds out what push can do here, and keeps the server's copy of this device's subscription fresh. */
export const loadPush = ({ state: { push }, effects }: Context) =>
  tryOrNotify(async () => {
    push.bannerHidden = effects.push.isBannerHidden()
    if (!effects.push.isSupported()) {
      push.status = effects.push.needsInstall() ? 'installRequired' : 'unsupported'
      return
    }
    const { publicKey } = await getJson<PushKeyDto>('/api/push/key')
    if (!publicKey) return
    push.publicKey = publicKey
    await effects.push.register()
    const subscription = await effects.push.getSubscription()
    if (subscription) {
      push.status = 'on'
      await saveSubscription(subscription)
    } else {
      push.status = Notification.permission === 'denied' ? 'blocked' : 'off'
    }
  })

export const enablePush = ({ state: { push }, effects }: Context) =>
  tryOrNotify(async () => {
    if (!push.publicKey) return
    try {
      const subscription = await effects.push.subscribe(push.publicKey)
      await saveSubscription(subscription)
      push.status = 'on'
    } catch (error) {
      if (Notification.permission === 'denied') {
        push.status = 'blocked'
        return
      }
      throw error
    }
  })

export const disablePush = ({ state: { push }, effects }: Context) =>
  tryOrNotify(async () => {
    const subscription = await effects.push.getSubscription()
    if (subscription) {
      // Both sides are tried, so one failing can't leave this device getting someone else's notifications.
      try {
        await subscription.unsubscribe()
      } finally {
        await deleteJson('/api/push/subscription', { endpoint: subscription.endpoint })
      }
    }
    if (push.status === 'on') push.status = 'off'
  })

export const hidePushBanner = ({ state: { push }, effects }: Context) => {
  push.bannerHidden = true
  effects.push.hideBanner()
}
