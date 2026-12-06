import { ChatMessageDto } from '~/types/data'

export interface ChatState {
  /** Messages on the shared list that is open. */
  messages: ChatMessageDto[]
  /** The newest message the user has read on that list. */
  lastReadMessageId: number
  /** Where the "Nye meldinger" divider goes. Set when the chat opens, so it stays put while reading. */
  dividerMessageId?: number
  isOpen: boolean
  /** True when the chat was opened from the list, so closing it can go back in history. */
  openedInApp: boolean
}

export const state: ChatState = {
  messages: [],
  lastReadMessageId: 0,
  isOpen: false,
  openedInApp: false,
}
