import { Icon, IconButton } from '@mui/material'
import { useOvermind } from './overmind'

// TODO: Move to NavContext
export const Actions = () => {
  const {
    state: {
      routing: { currentPage },
      myList: { isDeleting },
    },
    actions: {
      myList: { startSharingList, toggleDeleting },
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
  }
  return null
}
