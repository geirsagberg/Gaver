// PROTOTYPE: throwaway. The chat look settled in the grilling session (bubbles, native scroll, multiline input).
// Shared by all placement variants, because the question here is placement, not look.
import { Avatar, Box, Divider, Icon, IconButton, Link, TextField, Typography } from '@mui/material'
import { DateTime } from 'luxon'
import { Fragment, useLayoutEffect, useRef, useState } from 'react'
import { ChatMessageDto } from '~/types/data'

const maxLength = 500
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

const initials = (name: string) =>
  name
    .split(' ')
    .map((s) => s[0] ?? '')
    .join('')
    .substring(0, 2)

const dayLabel = (iso: string) => {
  const d = DateTime.fromISO(iso).startOf('day')
  const today = DateTime.now().startOf('day')
  if (d.equals(today)) return 'I dag'
  if (d.equals(today.minus({ days: 1 }))) return 'I går'
  return d.setLocale('nb').toLocaleString({ weekday: 'long', day: 'numeric', month: 'long' })
}

const time = (iso: string) => DateTime.fromISO(iso).toLocaleString(DateTime.TIME_24_SIMPLE)

const isTouch = () => window.matchMedia('(pointer: coarse)').matches

export const PrototypeChatThread = ({
  messages,
  currentUserId,
  firstUnreadId,
  onSend,
}: {
  messages: ChatMessageDto[]
  currentUserId: number
  firstUnreadId: number | null
  onSend: (text: string) => void
}) => {
  const [text, setText] = useState('')
  const scrollRef = useRef<HTMLDivElement>(null)
  const dividerRef = useRef<HTMLHRElement>(null)
  const didInitialScroll = useRef(false)

  useLayoutEffect(() => {
    const el = scrollRef.current
    if (!el) return
    if (!didInitialScroll.current && dividerRef.current) {
      dividerRef.current.scrollIntoView({ block: 'start' })
    } else {
      el.scrollTop = el.scrollHeight
    }
    didInitialScroll.current = true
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
        {messages.map((m, i) => {
          const prev = messages[i - 1]
          const next = messages[i + 1]
          const own = m.user.id === currentUserId
          const newDay = !prev || !DateTime.fromISO(prev.created).hasSame(DateTime.fromISO(m.created), 'day')
          const closeTo = (a?: ChatMessageDto, b?: ChatMessageDto) =>
            !!a &&
            !!b &&
            a.user.id === b.user.id &&
            Math.abs(DateTime.fromISO(a.created).diff(DateTime.fromISO(b.created), 'minutes').minutes) < groupGapMinutes
          const unreadStart = m.id === firstUnreadId
          const startsGroup = newDay || unreadStart || !closeTo(prev, m)
          const endsGroup = next?.id === firstUnreadId || !closeTo(m, next) ||
            !DateTime.fromISO(next!.created).hasSame(DateTime.fromISO(m.created), 'day')

          return (
            <Fragment key={m.id}>
              {newDay && (
                <Typography variant="caption" color="text.secondary" component="div" sx={{ textAlign: 'center', my: 1.5 }}>
                  {dayLabel(m.created)}
                </Typography>
              )}
              {unreadStart && (
                <Divider ref={dividerRef} sx={{ my: 1.5, color: 'primary.main', fontSize: 12, '&::before, &::after': { borderColor: 'primary.light' } }}>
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
                    {endsGroup && (
                      <Avatar src={m.user.pictureUrl || undefined} sx={{ width: 32, height: 32, fontSize: 14 }}>
                        {initials(m.user.name)}
                      </Avatar>
                    )}
                  </Box>
                )}
                <Box sx={{ maxWidth: '78%', display: 'flex', flexDirection: 'column', alignItems: own ? 'flex-end' : 'flex-start' }}>
                  {!own && startsGroup && (
                    <Typography variant="caption" color="text.secondary" sx={{ ml: 1.5, mb: 0.25 }}>
                      {m.user.name}
                    </Typography>
                  )}
                  <Box
                    sx={{
                      px: 1.5,
                      py: 0.75,
                      borderRadius: 2.5,
                      ...(own
                        ? { bgcolor: 'primary.main', color: 'primary.contrastText', borderBottomRightRadius: endsGroup ? 4 : 20 }
                        : { bgcolor: 'grey.200', color: 'text.primary', borderBottomLeftRadius: endsGroup ? 4 : 20 }),
                      whiteSpace: 'pre-wrap',
                      overflowWrap: 'anywhere',
                    }}>
                    <Typography variant="body2" component="div">
                      <Linkified text={m.text} />
                    </Typography>
                  </Box>
                  {endsGroup && (
                    <Typography variant="caption" color="text.secondary" sx={{ mx: 1.5, mt: 0.25, fontSize: 11 }}>
                      {time(m.created)}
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
