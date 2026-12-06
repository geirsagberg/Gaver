import { Badge, Box, Fab, Icon, IconButton, SwipeableDrawer, Typography } from '@mui/material'
import { find } from 'lodash-es'
import { useEffect } from 'react'
import { useActions, useAppState } from '~/overmind'
import ChatThread from './ChatThread'

/** Room the list must leave at the bottom so the chat button never hides the last wish. */
export const chatButtonClearance = 'calc(88px + env(safe-area-inset-bottom))'

export const ChatButton = () => {
  const {
    routing: { currentSharedListId },
    friends: { users },
  } = useAppState()
  const {
    chat: { openChat },
  } = useActions()
  const unreadCount = find(users, (u) => u.wishListId === currentSharedListId)?.unreadCount ?? 0

  return (
    <Fab
      color="primary"
      onClick={openChat}
      aria-label="Chat"
      sx={{ position: 'fixed', right: 16, bottom: 'calc(16px + env(safe-area-inset-bottom))' }}>
      <Badge badgeContent={unreadCount} color="secondary" overlap="circular">
        <Icon>chat</Icon>
      </Badge>
    </Fab>
  )
}

export const ChatDrawer = () => {
  const {
    chat: { messages, isOpen, dividerMessageId },
    auth: { user },
  } = useAppState()
  const {
    chat: { openChat, closeChat, addMessage, markRead },
  } = useActions()

  // Messages that arrive while the app is in the background are read when you come back to the open chat.
  useEffect(() => {
    if (!isOpen) return
    const onVisible = () => {
      if (document.visibilityState === 'visible') markRead()
    }
    document.addEventListener('visibilitychange', onVisible)
    return () => document.removeEventListener('visibilitychange', onVisible)
  }, [isOpen])

  return (
    <SwipeableDrawer
      anchor="right"
      open={isOpen}
      onOpen={openChat}
      onClose={closeChat}
      slotProps={{ paper: { sx: { width: 'min(100vw - 3rem, 420px)', height: '100dvh' } } }}>
      <Box sx={{ display: 'flex', alignItems: 'center', px: 1, py: 0.5, borderBottom: 1, borderColor: 'divider' }}>
        <Typography variant="h6" sx={{ flex: 1, pl: 1 }}>
          Chat
        </Typography>
        <IconButton onClick={closeChat} aria-label="Lukk">
          <Icon>close</Icon>
        </IconButton>
      </Box>
      <Box sx={{ flex: 1, minHeight: 0 }}>
        {isOpen && (
          <ChatThread
            messages={messages}
            currentUserId={user?.id}
            dividerMessageId={dividerMessageId}
            onSend={addMessage}
          />
        )}
      </Box>
    </SwipeableDrawer>
  )
}
