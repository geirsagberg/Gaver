// PROTOTYPE: throwaway. In-memory chat with fake messages and read state, so each variant can show unread badges.
import { DateTime } from 'luxon'
import { useState } from 'react'
import { useAppState } from '~/overmind'
import { ChatMessageDto, ChatUserDto } from '~/types/data'

const kari: ChatUserDto = { id: -1, name: 'Kari Nordmann', pictureUrl: '' }
const ola: ChatUserDto = { id: -2, name: 'Ola Hansen', pictureUrl: '' }

const incomingTexts = [
  'Noen som har kjøpt boka?',
  'Jeg kan ta den!',
  'Fant den billigere her: https://example.com/bok',
  'Skal vi spleise på noe større?',
]

const at = (daysAgo: number, hour: number, minute: number) =>
  DateTime.now().minus({ days: daysAgo }).set({ hour, minute }).toISO()!

const seed = (me: ChatUserDto): ChatMessageDto[] => [
  { id: 1, user: kari, created: at(2, 18, 2), text: 'Hei! Skal vi koordinere julegavene her?' },
  { id: 2, user: kari, created: at(2, 18, 3), text: 'Jeg tenkte å ta skjerfet.' },
  { id: 3, user: me, created: at(2, 19, 40), text: 'Supert, da tar jeg brettspillet.' },
  { id: 4, user: ola, created: at(1, 9, 15), text: 'Jeg er med på å spleise på kaffemaskinen hvis noen vil.\nHar sett på et par modeller.' },
  { id: 5, user: me, created: at(1, 9, 30), text: 'Gjerne!' },
  { id: 6, user: me, created: at(1, 9, 31), text: 'Hvor mye tenker du?' },
  { id: 7, user: ola, created: at(0, 8, 5), text: 'Rundt 1500 hver. Denne ser bra ut: https://example.com/kaffemaskin' },
  { id: 8, user: kari, created: at(0, 8, 20), text: 'Høres bra ut 👍' },
  { id: 9, user: kari, created: at(0, 8, 21), text: 'Jeg kan bestille i morgen.' },
]

export const usePrototypeChat = () => {
  const { auth } = useAppState()
  const me: ChatUserDto = { id: auth.user?.id ?? 0, name: auth.user?.name ?? 'Meg', pictureUrl: auth.user?.pictureUrl ?? '' }
  const [messages, setMessages] = useState(() => seed(me))
  const [lastReadId, setLastReadId] = useState(6)
  // Where the "new messages" divider sits. Frozen when the chat opens, so it doesn't jump while you read.
  const [dividerId, setDividerId] = useState<number | null>(null)
  const [open, setOpenState] = useState(false)

  const lastId = messages[messages.length - 1]?.id ?? 0
  const unread = messages.filter((m) => m.id > lastReadId && m.user.id !== me.id).length

  const setOpen = (value: boolean) => {
    if (value && !open) {
      setDividerId(messages.find((m) => m.id > lastReadId && m.user.id !== me.id)?.id ?? null)
      setLastReadId(lastId)
    }
    setOpenState(value)
  }

  const append = (user: ChatUserDto, text: string) => {
    const message = { id: lastId + 1, user, created: DateTime.now().toISO()!, text }
    setMessages((ms) => [...ms, message])
    if (open) setLastReadId(message.id)
  }

  return {
    me,
    messages,
    unread,
    open,
    setOpen,
    dividerId: open ? dividerId : null,
    send: (text: string) => append(me, text),
    simulateIncoming: () => append(messages.length % 2 ? ola : kari, incomingTexts[messages.length % incomingTexts.length]),
  }
}

export type PrototypeChat = ReturnType<typeof usePrototypeChat>
