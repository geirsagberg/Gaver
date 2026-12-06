import { getJson } from '~/utils/ajax'
import { FriendDto } from '~/types/data'

export const getFriends = () => getJson<FriendDto[]>('/api/friends')
