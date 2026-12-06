import { tryOrNotify } from '~/utils'
import AuthService from '~/utils/AuthService'
import { showError } from '~/utils/notifications'
import { Context } from '..'
import { RouteCallbackArgs } from '../routing/effects'

export const logOut = async ({ state, actions }: Context) => {
  // A shared browser should not get the next person's notifications.
  await actions.push.disablePush()
  await AuthService.logout()
  state.auth = {}
}

export const logIn = async (_: Context, fakeName?: string) => {
  await AuthService.login(fakeName)
}

export const checkSession = ({
  state,
  effects,
  actions: {
    friends: { loadFriends },
    userGroups: { loadUserGroups },
    chat: { onMessageAdded },
    push: { loadPush },
    sharedLists: { onRefresh, onUpdateUsers, onReconnected },
  },
}: Context) =>
  tryOrNotify(async () => {
    if (state.auth.isLoggedIn) return

    if (AuthService.isAuthenticated()) {
      try {
        state.auth.isLoggingIn = true
        state.auth.user = await effects.api.getUserInfo()
        state.auth.isLoggedIn = true
        await Promise.all([loadFriends(), loadUserGroups()])
        effects.sharedLists.connectHub({ onRefresh, onUpdateUsers, onMessageAdded, onReconnected })
        loadPush()
      } finally {
        state.auth.isLoggingIn = false
      }
    }
  })

export const handleAuthentication = ({ effects }: Context) => {
  AuthService.handleAuthentication(async ({ returnUrl, error }) => {
    if (error) {
      console.error(error)
      showError('Noe gikk galt ved innloggingen. Prøv igjen om litt.')
    } else {
      effects.routing.redirect(returnUrl || '')
    }
  })
}

export const redirectIfNotLoggedIn = (
  { actions }: Context,
  { next }: RouteCallbackArgs
) => {
  if (AuthService.isAuthenticated()) {
    next()
  } else {
    actions.auth.logIn()
  }
}
