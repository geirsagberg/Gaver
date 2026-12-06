// PROTOTYPE: throwaway. Question: where should the chat live on a shared list?
// Four variants of the existing shared list page, switchable via `?variant=A|B|C|D`.
import {
  Avatar,
  AvatarGroup,
  Badge,
  BottomNavigation,
  BottomNavigationAction,
  Box,
  Fab,
  Icon,
  IconButton,
  Paper,
  SwipeableDrawer,
  Typography,
  useMediaQuery,
  useTheme,
} from '@mui/material'
import { ReactNode, useEffect, useState } from 'react'
import { pageWidth } from '~/theme'
import { PrototypeChatThread } from './PrototypeChatThread'
import { PrototypeChat } from './usePrototypeChat'

// The app bar is fixed: 56px on phones, 64px from the `sm` breakpoint.
const belowAppBar = { top: { xs: 56, sm: 64 } }
const bottomNavHeight = 56

const Thread = ({ chat }: { chat: PrototypeChat }) => (
  <PrototypeChatThread messages={chat.messages} currentUserId={chat.me.id} firstUnreadId={chat.dividerId} onSend={chat.send} />
)

const ListColumn = ({ list, bottomPadding = 0 }: { list: ReactNode; bottomPadding?: number }) => (
  <Box sx={{ width: '100%', maxWidth: pageWidth, p: 2, pb: `calc(1rem + ${bottomPadding}px)` }}>{list}</Box>
)

const ChatTabs = ({ chat, list }: { chat: PrototypeChat; list: ReactNode }) => (
  <>
    {chat.open ? (
      <Box sx={{ position: 'fixed', ...belowAppBar, bottom: bottomNavHeight, left: 0, right: 0, display: 'flex', justifyContent: 'center' }}>
        <Box sx={{ width: '100%', maxWidth: pageWidth }}>
          <Thread chat={chat} />
        </Box>
      </Box>
    ) : (
      <ListColumn list={list} bottomPadding={bottomNavHeight} />
    )}
    <Paper elevation={8} sx={{ position: 'fixed', bottom: 0, left: 0, right: 0, pb: 'env(safe-area-inset-bottom)' }}>
      <BottomNavigation showLabels value={chat.open ? 1 : 0} onChange={(_, v) => chat.setOpen(v === 1)}>
        <BottomNavigationAction label="Ønsker" icon={<Icon>redeem</Icon>} />
        <BottomNavigationAction
          label="Chat"
          icon={
            <Badge badgeContent={chat.unread} color="secondary">
              <Icon>chat</Icon>
            </Badge>
          }
        />
      </BottomNavigation>
    </Paper>
  </>
)

/** A: Keep the drawer, but make it findable with a floating button and badge. */
export const VariantA = ({ chat, list }: { chat: PrototypeChat; list: ReactNode }) => (
  <>
    <ListColumn list={list} bottomPadding={72} />
    <Fab
      color="primary"
      onClick={() => chat.setOpen(true)}
      sx={{ position: 'fixed', right: 16, bottom: 'calc(16px + env(safe-area-inset-bottom))' }}
      aria-label="Chat">
      <Badge badgeContent={chat.unread} color="secondary" overlap="circular">
        <Icon>chat</Icon>
      </Badge>
    </Fab>
    <SwipeableDrawer
      anchor="right"
      open={chat.open}
      onOpen={() => chat.setOpen(true)}
      onClose={() => chat.setOpen(false)}
      slotProps={{ paper: { sx: { width: 'min(100vw - 3rem, 420px)', height: '100dvh' } } }}>
      <Box sx={{ display: 'flex', alignItems: 'center', px: 1, py: 0.5, borderBottom: 1, borderColor: 'divider' }}>
        <Typography variant="h6" sx={{ flex: 1, pl: 1 }}>
          Chat
        </Typography>
        <IconButton onClick={() => chat.setOpen(false)} aria-label="Lukk">
          <Icon>close</Icon>
        </IconButton>
      </Box>
      <Box sx={{ flex: 1, minHeight: 0 }}>
        <Thread chat={chat} />
      </Box>
    </SwipeableDrawer>
  </>
)
VariantA.label = 'Skuff + flytende knapp'

/** B: Bottom tabs "Ønsker / Chat" (each would get its own route). */
export const VariantB = ({ chat, list }: { chat: PrototypeChat; list: ReactNode }) => <ChatTabs chat={chat} list={list} />
VariantB.label = 'Faner nederst'

/** C: A chat card at the top of the list, previewing the latest message; opens the chat as its own page. */
export const VariantC = ({ chat, list }: { chat: PrototypeChat; list: ReactNode }) => {
  const last = chat.messages[chat.messages.length - 1]
  const senders = [...new Map(chat.messages.slice().reverse().map((m) => [m.user.id, m.user])).values()].slice(0, 3)
  if (chat.open) {
    return (
      <Box sx={{ position: 'fixed', ...belowAppBar, bottom: 0, left: 0, right: 0, display: 'flex', justifyContent: 'center', bgcolor: 'background.default', zIndex: 1 }}>
        <Box sx={{ width: '100%', maxWidth: pageWidth, display: 'flex', flexDirection: 'column' }}>
          <Box sx={{ display: 'flex', alignItems: 'center', px: 0.5, borderBottom: 1, borderColor: 'divider', bgcolor: 'background.paper' }}>
            <IconButton onClick={() => chat.setOpen(false)} aria-label="Tilbake">
              <Icon>arrow_back</Icon>
            </IconButton>
            <Typography variant="subtitle1">Chat</Typography>
          </Box>
          <Box sx={{ flex: 1, minHeight: 0 }}>
            <Thread chat={chat} />
          </Box>
        </Box>
      </Box>
    )
  }
  return (
    <ListColumn
      list={
        <>
          <Paper
            onClick={() => chat.setOpen(true)}
            sx={{ display: 'flex', alignItems: 'center', gap: 1.5, p: 1.5, mb: 2, cursor: 'pointer', '&:hover': { bgcolor: 'action.hover' } }}>
            <AvatarGroup max={3} sx={{ '& .MuiAvatar-root': { width: 32, height: 32, fontSize: 14 } }}>
              {senders.map((u) => (
                <Avatar key={u.id} src={u.pictureUrl || undefined}>
                  {u.name[0]}
                </Avatar>
              ))}
            </AvatarGroup>
            <Box sx={{ flex: 1, minWidth: 0 }}>
              <Typography variant="subtitle2">Chat</Typography>
              <Typography variant="body2" color="text.secondary" noWrap>
                {last ? `${last.user.id === chat.me.id ? 'Du' : last.user.name.split(' ')[0]}: ${last.text}` : 'Ingen meldinger enda'}
              </Typography>
            </Box>
            <Badge badgeContent={chat.unread} color="secondary" sx={{ mr: 1.5 }} />
            <Icon color="action">chevron_right</Icon>
          </Paper>
          {list}
        </>
      }
    />
  )
}
VariantC.label = 'Chat-kort øverst'

/** D: Side by side on wide screens; tabs like B on phones. */
export const VariantD = ({ chat, list }: { chat: PrototypeChat; list: ReactNode }) => {
  const theme = useTheme()
  const wide = useMediaQuery(theme.breakpoints.up('md'))
  const { setOpen } = chat
  useEffect(() => {
    if (wide) setOpen(true)
  }, [wide])

  if (!wide) return <ChatTabs chat={chat} list={list} />
  return (
    <Box sx={{ display: 'flex', gap: 3, width: '100%', maxWidth: 1080, px: 2, justifyContent: 'center' }}>
      <Box sx={{ flex: 1, maxWidth: pageWidth, py: 2 }}>{list}</Box>
      <Paper
        sx={{
          width: 400,
          flexShrink: 0,
          position: 'sticky',
          top: 80,
          height: 'calc(100dvh - 96px)',
          mt: 2,
          overflow: 'hidden',
          display: 'flex',
          flexDirection: 'column',
        }}>
        <Typography variant="subtitle1" sx={{ px: 2, py: 1.5, borderBottom: 1, borderColor: 'divider' }}>
          Chat
        </Typography>
        <Box sx={{ flex: 1, minHeight: 0 }}>
          <Thread chat={chat} />
        </Box>
      </Paper>
    </Box>
  )
}
VariantD.label = 'Side om side (bred) / faner (mobil)'
