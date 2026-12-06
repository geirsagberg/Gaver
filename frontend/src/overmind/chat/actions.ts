import { find, last, some, sortBy, uniqBy } from 'lodash-es'
import { ChatDto, ChatMessageDto } from '~/types/data'
import { tryOrNotify } from '~/utils'
import { getJson, postJson } from '~/utils/ajax'
import { Context } from '..'

/** Opens the chat drawer from the list, as its own history entry. */
export const openChat = ({ state, effects }: Context) => {
  const listId = state.routing.currentSharedListId
  if (!listId || state.chat.isOpen) return
  state.chat.openedInApp = true
  effects.routing.showSharedList(listId, { chat: true })
}

export const closeChat = ({ state, effects }: Context) => {
  const listId = state.routing.currentSharedListId
  if (!listId || !state.chat.isOpen) return
  if (state.chat.openedInApp) {
    history.back()
  } else {
    // Opened from a link, such as a notification: there is no list page to go back to.
    effects.routing.redirect(`/list/${listId}`)
  }
}

/** Follows the route. Opening marks the chat read and places the "Nye meldinger" divider. */
export const setChatOpen = ({ state: { chat, auth }, actions }: Context, open: boolean) => {
  if (open && !chat.isOpen) {
    chat.dividerMessageId = find(
      chat.messages,
      (m) => m.id > chat.lastReadMessageId && m.user.id !== auth.user?.id
    )?.id
    chat.isOpen = true
    actions.chat.markRead()
  } else if (!open) {
    chat.isOpen = false
    chat.openedInApp = false
    chat.dividerMessageId = undefined
  }
}

export const markRead = ({ state: { chat, routing, friends }, effects }: Context) =>
  tryOrNotify(async () => {
    const listId = routing.currentSharedListId
    if (!listId) return
    // Cleared even when there is nothing new to save, since another device may have read it already.
    const friend = find(friends.users, (u) => u.wishListId === listId)
    if (friend) friend.unreadCount = 0
    effects.push.closeNotifications(listId)
    const lastId = last(chat.messages)?.id
    if (!lastId || lastId <= chat.lastReadMessageId) return
    chat.lastReadMessageId = lastId
    await postJson(`/api/chat/${listId}/read`, { lastReadMessageId: lastId })
  })

export const addMessage = ({ state }: Context, text: string) =>
  tryOrNotify(async () => {
    const listId = state.routing.currentSharedListId
    const message = await postJson<ChatMessageDto>(`/api/chat/${listId}`, { text })
    if (state.routing.currentSharedListId === listId) appendMessage(state.chat.messages, message)
  })

/** The same message can come both from a load or send response and live, so add it once. */
const appendMessage = (messages: ChatMessageDto[], message: ChatMessageDto) => {
  if (!some(messages, (m) => m.id === message.id)) messages.push(message)
}

export const clearMessages = ({ state }: Context) => {
  state.chat.messages = []
  state.chat.lastReadMessageId = 0
}

export const loadMessages = ({ state }: Context, listId: number) =>
  tryOrNotify(async () => {
    const { messages, lastReadMessageId } = await getJson<ChatDto>(`/api/chat/${listId}`)
    if (state.routing.currentSharedListId !== listId) return
    // Keeps messages that arrived live while this was loading.
    state.chat.messages = sortBy(uniqBy([...messages, ...state.chat.messages], (m) => m.id), (m) => m.id)
    state.chat.lastReadMessageId = lastReadMessageId
  })

/** A message from someone else on any list the user can see. */
export const onMessageAdded = ({ state: { chat, routing, friends }, actions }: Context, message: ChatMessageDto) => {
  const isOpenList = message.wishListId === routing.currentSharedListId
  if (isOpenList) appendMessage(chat.messages, message)
  if (isOpenList && chat.isOpen && document.visibilityState === 'visible') {
    actions.chat.markRead()
  } else {
    const friend = find(friends.users, (u) => u.wishListId === message.wishListId)
    if (friend) friend.unreadCount++
  }
}
