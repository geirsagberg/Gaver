import { some } from 'lodash-es'
import { SharedListDto } from '~/types/data'
import { tryOrNotify } from '~/utils'
import { getJson, putJson } from '~/utils/ajax'
import { normalizeArrays } from '~/utils/normalize'
import { Context } from '..'
import { RouteCallbackArgs } from '../routing/effects'
import { User } from './state'

export const onUpdateUsers = ({ state }: Context, users: Dictionary<User>) => {
  state.sharedLists.users = {
    ...state.sharedLists.users,
    ...users,
  }
}

let latestNavigation = 0
let loadingList: Promise<unknown> = Promise.resolve()

export const handleSharedList = async (
  {
    actions,
    state: { auth, friends, routing },
    effects: {
      routing: { redirect },
      sharedLists: { subscribeList },
    },
  }: Context,
  args: RouteCallbackArgs
) => {
  const {
    routing: { setCurrentPage, setCurrentSharedList },
    chat: { clearMessages, loadMessages, setChatOpen },
    sharedLists: { loadSharedList },
  } = actions
  const listId = +args.params['listId']
  const view = args.params['view']
  if (listId === auth.user?.wishListId) {
    redirect('/')
  } else if (!some(friends.users, (u) => u.wishListId === listId) || (view && view !== 'chat')) {
    redirect('/notfound')
  } else {
    const navigation = ++latestNavigation
    setCurrentPage('sharedList')
    if (routing.currentSharedListId !== listId) {
      setCurrentSharedList(listId)
      clearMessages()
      loadingList = Promise.all([loadSharedList(listId), loadMessages(listId)])
    }
    // Opening the chat while the list loads waits for it, and only the latest route sets the drawer.
    await loadingList
    if (navigation !== latestNavigation) return
    setChatOpen(view === 'chat')
    await subscribeList(listId)
  }
}

export const leaveSharedList = async ({
  actions,
  state: { routing },
  effects: {
    sharedLists: { unsubscribeList },
  },
}: Context) => {
  if (routing.currentSharedListId === undefined) return
  latestNavigation++
  actions.chat.setChatOpen(false)
  actions.routing.setCurrentSharedList(undefined)
  await unsubscribeList()
}

/** Loads what may have changed while the live connection was down. */
export const onReconnected = async ({ actions, state: { routing, chat } }: Context) => {
  const listId = routing.currentSharedListId
  if (!listId) {
    actions.friends.loadFriends()
    return
  }
  actions.sharedLists.loadSharedList(listId)
  await Promise.all([actions.friends.loadFriends(), actions.chat.loadMessages(listId)])
  if (chat.isOpen && document.visibilityState === 'visible') actions.chat.markRead()
}

/** Called when the live connection reports that someone changed the open list. */
export const onRefresh = ({ actions, state: { routing } }: Context) => {
  if (routing.currentSharedListId) actions.sharedLists.loadSharedList(routing.currentSharedListId)
}

export const loadSharedList = (
  {
    state: {
      sharedLists,
      auth: { user },
    },
  }: Context,
  listId: number
) =>
  tryOrNotify(async () => {
    if (user) {
      const result = await getJson<SharedListDto>('/api/SharedLists/' + listId)
      const normalized = normalizeArrays(result, ['wishesOrder'])
      const { users, ...sharedList } = normalized
      sharedLists.wishLists[sharedList.id] = sharedList
      sharedLists.users = { ...sharedLists.users, ...users, [user.id]: user }
    }
  })

export const setBought = (
  {
    state: {
      auth: { user },
      currentSharedList,
    },
  }: Context,
  { wishId, isBought }: { wishId: number; isBought: boolean }
) =>
  tryOrNotify(async () => {
    if (!currentSharedList) {
      throw new Error('Ønskelisten er ikke lastet')
    }
    if (!user) {
      throw new Error('Du er ikke logget inn')
    }
    const listId = currentSharedList.id
    await putJson(`/api/SharedLists/${listId}/${wishId}/Bought`, { isBought })
    currentSharedList.wishes[wishId].boughtByUserId = isBought
      ? user.id
      : undefined
  })
