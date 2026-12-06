import { HubConnection, HubConnectionBuilder, HubConnectionState, LogLevel } from '@microsoft/signalr'
import { keyBy } from 'lodash-es'
import { ChatMessageDto, UserDto } from '~/types/data'
import { isDevelopment } from '~/utils'
import AuthService from '~/utils/AuthService'

type HubHandlers = {
  onRefresh: () => any
  onUpdateUsers: (users: Dictionary<UserDto>) => any
  onMessageAdded: (message: ChatMessageDto) => any
  /** Called after a lost connection is back, so missed updates can be loaded. */
  onReconnected: () => any
}

let connection: HubConnection | undefined
let subscribedListId: number | undefined
let readingListId: number | undefined

/**
 * Opens the one live connection for this session in the background, and keeps it open.
 * The server adds it to the user's own group for chat messages.
 */
export const connectHub = (handlers: HubHandlers) => {
  if (connection) return
  const hub = new HubConnectionBuilder()
    .withUrl(`${document.location.origin}/hub`, {
      accessTokenFactory: () => AuthService.loadAccessToken(),
    })
    .configureLogging(isDevelopment ? LogLevel.Debug : LogLevel.Warning)
    .build()
  connection = hub
  // Handlers must not return a value, or SignalR sends it to the server as a result.
  hub.on('refresh', () => {
    handlers.onRefresh()
  })
  hub.on('updateUsers', (users: UserDto[]) => {
    handlers.onUpdateUsers(keyBy(users, (u) => u.id))
  })
  hub.on('messageAdded', (message: ChatMessageDto) => {
    handlers.onMessageAdded(message)
  })
  let hasConnected = false
  const start = async () => {
    try {
      await hub.start()
      if (subscribedListId) await hub.invoke('subscribe', subscribedListId)
      if (readingListId) await hub.invoke('readChat', readingListId)
      if (hasConnected) handlers.onReconnected()
      hasConnected = true
    } catch {
      setTimeout(start, 5000)
    }
  }
  hub.onclose(start)
  start()
}

/** Follows live changes to one shared list. Only one list is followed at a time. */
export const subscribeList = async (listId: number) => {
  if (subscribedListId === listId) return
  await unsubscribeList()
  subscribedListId = listId
  if (connection?.state === HubConnectionState.Connected) {
    await connection.invoke('subscribe', listId)
  }
}

export const unsubscribeList = async () => {
  const listId = subscribedListId
  subscribedListId = undefined
  if (listId && connection?.state === HubConnectionState.Connected) {
    await connection.invoke('unsubscribe', listId)
  }
}

/** Tells the server which chat is on screen, so it sends no push for it. */
export const readChat = async (listId: number | undefined) => {
  if (readingListId === listId) return
  readingListId = listId
  if (connection?.state === HubConnectionState.Connected) {
    await connection.invoke('readChat', listId ?? null)
  }
}
