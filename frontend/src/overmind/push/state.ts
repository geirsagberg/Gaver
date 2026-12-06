/**
 * - unsupported: this browser can't get push, or push is off on the server.
 * - installRequired: iPhone or iPad in the browser; push needs the app on the home screen.
 * - blocked: the user said no to notifications in the browser.
 */
export type PushStatus = 'unsupported' | 'installRequired' | 'blocked' | 'off' | 'on'

export interface PushState {
  status: PushStatus
  publicKey?: string
  /** The user closed the banner in the chat on this device. */
  bannerHidden: boolean
}

export const state: PushState = {
  status: 'unsupported',
  bannerHidden: false,
}
