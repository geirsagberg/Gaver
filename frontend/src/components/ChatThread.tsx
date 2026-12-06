import { Box, Divider, Icon, IconButton, Link, TextField, Typography } from '@mui/material'
import { DateTime } from 'luxon'
import { Fragment, useLayoutEffect, useRef, useState } from 'react'
import { ChatMessageDto } from '~/types/data'
import PictureAvatar from './PictureAvatar'

const maxLength = 500
/** Messages from the same person this close together share one avatar, name and time. */
const groupGapMinutes = 5

const urlPattern = /(https?:\/\/[^\s]+)/g

const Linkified = ({ text }: { text: string }) => (
  <>
    {text.split(urlPattern).map((part, i) =>
      i % 2 === 1 ? (
        <Link key={i} href={part} target="_blank" rel="noopener" color="inherit" sx={{ wordBreak: 'break-all' }}>
          {part}
        </Link>
      ) : (
        <Fragment key={i}>{part}</Fragment>
      )
    )}
  </>
)

const dayLabel = (created: DateTime) => {
  const day = created.startOf('day')
  const today = DateTime.now().startOf('day')
  if (day.equals(today)) return 'I dag'
  if (day.equals(today.minus({ days: 1 }))) return 'I går'
  return day.setLocale('nb').toLocaleString({ weekday: 'long', day: 'numeric', month: 'long' })
}

const sameGroup = (a: ChatMessageDto | undefined, b: ChatMessageDto | undefined) => {
  if (!a || !b || a.user.id !== b.user.id) return false
  const aCreated = DateTime.fromISO(a.created)
  const bCreated = DateTime.fromISO(b.created)
  return aCreated.hasSame(bCreated, 'day') && Math.abs(bCreated.diff(aCreated, 'minutes').minutes) < groupGapMinutes
}

/** Touch keyboards have no easy Shift+Enter, so Enter adds a new line there and the button sends. */
const isTouch = () => window.matchMedia('(pointer: coarse)').matches

const ChatThread = ({
  messages,
  currentUserId,
  dividerMessageId,
  onSend,
}: {
  messages: ChatMessageDto[]
  currentUserId?: number
  dividerMessageId?: number
  onSend: (text: string) => void
}) => {
  const [text, setText] = useState('')
  const scrollRef = useRef<HTMLDivElement>(null)
  const dividerRef = useRef<HTMLHRElement>(null)
  const hasScrolled = useRef(false)

  // Start at the divider if there is one, otherwise at the newest message; follow new messages after that.
  useLayoutEffect(() => {
    const scroller = scrollRef.current
    if (!scroller) return
    if (!hasScrolled.current && dividerRef.current) {
      dividerRef.current.scrollIntoView({ block: 'start' })
    } else {
      scroller.scrollTop = scroller.scrollHeight
    }
    hasScrolled.current = true
  }, [messages.length])

  const send = () => {
    const trimmed = text.trim()
    if (!trimmed) return
    onSend(trimmed)
    setText('')
  }

  return (
    <Box sx={{ display: 'flex', flexDirection: 'column', height: '100%', minHeight: 0, bgcolor: 'background.default' }}>
      <Box ref={scrollRef} sx={{ flex: 1, overflowY: 'auto', overscrollBehavior: 'contain', px: 1.5, py: 1 }}>
        {messages.length === 0 && (
          <Typography color="text.secondary" sx={{ textAlign: 'center', mt: 4 }}>
            Ingen meldinger enda
          </Typography>
        )}
        {messages.map((message, i) => {
          const previous = messages[i - 1]
          const next = messages[i + 1]
          const created = DateTime.fromISO(message.created)
          const own = message.user.id === currentUserId
          const newDay = !previous || !DateTime.fromISO(previous.created).hasSame(created, 'day')
          const startsUnread = message.id === dividerMessageId
          const startsGroup = startsUnread || !sameGroup(previous, message)
          const endsGroup = next?.id === dividerMessageId || !sameGroup(message, next)

          return (
            <Fragment key={message.id}>
              {newDay && (
                <Typography variant="caption" color="text.secondary" component="div" sx={{ textAlign: 'center', my: 1.5 }}>
                  {dayLabel(created)}
                </Typography>
              )}
              {startsUnread && (
                <Divider
                  ref={dividerRef}
                  sx={{
                    my: 1.5,
                    color: 'primary.main',
                    fontSize: 12,
                    '&::before, &::after': { borderColor: 'primary.light' },
                  }}>
                  Nye meldinger
                </Divider>
              )}
              <Box
                sx={{
                  display: 'flex',
                  flexDirection: own ? 'row-reverse' : 'row',
                  alignItems: 'flex-end',
                  gap: 1,
                  mt: startsGroup ? 1.5 : 0.25,
                }}>
                {!own && (
                  <Box sx={{ width: 32, flexShrink: 0 }}>
                    {endsGroup && <PictureAvatar user={message.user} sx={{ width: 32, height: 32, fontSize: 14 }} />}
                  </Box>
                )}
                <Box
                  sx={{
                    maxWidth: '78%',
                    display: 'flex',
                    flexDirection: 'column',
                    alignItems: own ? 'flex-end' : 'flex-start',
                  }}>
                  {!own && startsGroup && (
                    <Typography variant="caption" color="text.secondary" sx={{ ml: 1.5, mb: 0.25 }}>
                      {message.user.name}
                    </Typography>
                  )}
                  <Box
                    sx={{
                      px: 1.5,
                      py: 0.75,
                      borderRadius: 2.5,
                      whiteSpace: 'pre-wrap',
                      overflowWrap: 'anywhere',
                      ...(own
                        ? {
                            bgcolor: 'primary.main',
                            color: 'primary.contrastText',
                            borderBottomRightRadius: endsGroup ? 4 : 20,
                          }
                        : { bgcolor: 'grey.200', color: 'text.primary', borderBottomLeftRadius: endsGroup ? 4 : 20 }),
                    }}>
                    <Typography variant="body2" component="div">
                      <Linkified text={message.text} />
                    </Typography>
                  </Box>
                  {endsGroup && (
                    <Typography variant="caption" color="text.secondary" sx={{ mx: 1.5, mt: 0.25, fontSize: 11 }}>
                      {created.toLocaleString(DateTime.TIME_24_SIMPLE)}
                    </Typography>
                  )}
                </Box>
              </Box>
            </Fragment>
          )
        })}
      </Box>
      <Box
        component="form"
        onSubmit={(e) => {
          e.preventDefault()
          send()
        }}
        sx={{
          display: 'flex',
          alignItems: 'flex-end',
          gap: 0.5,
          p: 1,
          pb: 'max(0.5rem, env(safe-area-inset-bottom))',
          borderTop: 1,
          borderColor: 'divider',
          bgcolor: 'background.paper',
        }}>
        <TextField
          placeholder="Skriv en melding"
          multiline
          maxRows={5}
          size="small"
          fullWidth
          value={text}
          onChange={(e) => setText(e.target.value)}
          onKeyDown={(e) => {
            if (e.key === 'Enter' && !e.shiftKey && !isTouch()) {
              e.preventDefault()
              send()
            }
          }}
          slotProps={{ htmlInput: { maxLength } }}
          sx={{ '& .MuiOutlinedInput-root': { borderRadius: 5 } }}
        />
        <IconButton type="submit" color="primary" disabled={!text.trim()} aria-label="Send">
          <Icon>send</Icon>
        </IconButton>
      </Box>
    </Box>
  )
}

export default ChatThread
