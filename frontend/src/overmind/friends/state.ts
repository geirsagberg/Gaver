import { FriendDto } from '~/types/data'

export interface FriendsState {
  users: Dictionary<FriendDto>
}

export const state: FriendsState = {
  users: {},
}
