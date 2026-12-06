import { Icon, IconButton } from '@mui/material'
import { useOvermind } from './overmind'
import { isDevelopment } from './utils'

// TODO: Move to NavContext
export const Actions = () => {
  const {
    state: {
      routing: { currentPage },
      myList: { isDeleting },
    },
    actions: {
      myList: { startSharingList, toggleDeleting },
      chat: { toggleChat },
    },
  } = useOvermind()
  switch (currentPage) {
    case 'myList':
      return (
        <>
          <IconButton color="inherit" onClick={toggleDeleting} size="large">
            <Icon>{isDeleting ? 'close' : 'delete'}</Icon>
          </IconButton>
          <IconButton color="inherit" onClick={startSharingList} size="large">
            <Icon>share</Icon>
          </IconButton>
        </>
      )
    case 'sharedList':
      // PROTOTYPE: the chat placement prototype replaces this button in development.
      if (isDevelopment) return null
      return (
        <>
          <IconButton color="inherit" onClick={toggleChat} size="large">
            <Icon>chat</Icon>
          </IconButton>
        </>
      )
  }
  return null
}
