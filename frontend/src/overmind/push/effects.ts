const bannerHiddenKey = 'pushBannerHidden'

export const isSupported = () => 'serviceWorker' in navigator && 'PushManager' in window && 'Notification' in window

/** Safari on iPhone and iPad only offers push to apps added to the home screen. */
export const needsInstall = () =>
  /iPhone|iPad|iPod/.test(navigator.userAgent) && !window.matchMedia('(display-mode: standalone)').matches

export const getSubscription = async () => {
  const registration = await navigator.serviceWorker.getRegistration()
  return (await registration?.pushManager.getSubscription()) ?? undefined
}

/** Done ahead of time, so turning push on can subscribe straight from the tap, as Safari requires. */
export const register = () => navigator.serviceWorker.register('/sw.js')

export const subscribe = async (publicKey: string) => {
  const registration = await navigator.serviceWorker.ready
  return await registration.pushManager.subscribe({
    userVisibleOnly: true,
    applicationServerKey: fromBase64Url(publicKey),
  })
}

/** Removes the notification for a list once its chat has been read. */
export const closeNotifications = async (listId: number) => {
  const registration = await navigator.serviceWorker?.getRegistration()
  const notifications = (await registration?.getNotifications({ tag: `chat-${listId}` })) ?? []
  notifications.forEach((n) => n.close())
}

export const isBannerHidden = () => {
  try {
    return localStorage.getItem(bannerHiddenKey) === 'true'
  } catch {
    return false
  }
}

export const hideBanner = () => {
  try {
    localStorage.setItem(bannerHiddenKey, 'true')
  } catch {
    // The banner comes back next time; nothing else depends on it.
  }
}

const fromBase64Url = (value: string) => {
  const base64 = (value + '='.repeat((4 - (value.length % 4)) % 4)).replace(/-/g, '+').replace(/_/g, '/')
  return Uint8Array.from(atob(base64), (c) => c.charCodeAt(0))
}
