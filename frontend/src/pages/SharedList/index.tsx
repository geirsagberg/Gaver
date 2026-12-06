import { Box, Paper, Typography } from '@mui/material'
import { map } from 'lodash-es'
import { ChatButton, chatButtonClearance, ChatDrawer } from '~/components/Chat'
import Loading from '~/components/Loading'
import { useAppState } from '~/overmind'
import { pageWidth } from '~/theme'
import { useNavContext } from '~/utils/hooks'
import SharedWishListItem from './SharedWishListItem'

const SharedListPage = () => {
  const { currentSharedOrderedWishes, currentSharedListOwner } = useAppState()
  useNavContext(
    {
      title: currentSharedListOwner ? currentSharedListOwner.name : '',
    },
    [currentSharedListOwner]
  )
  return currentSharedOrderedWishes ? (
    <Box
      sx={{
        width: '100%',
        maxWidth: pageWidth,
        padding: '1rem',
        paddingBottom: chatButtonClearance,
        userSelect: 'none',
      }}>
      {map(currentSharedOrderedWishes, (wish) => (
        <SharedWishListItem key={wish.id} wishId={wish.id} />
      ))}
      {currentSharedOrderedWishes.length === 0 && (
        <Paper
          sx={{
            padding: '1rem',
          }}>
          <Typography>Ingen ønsker enda.</Typography>
        </Paper>
      )}
      <ChatButton />
      <ChatDrawer />
    </Box>
  ) : (
    <Loading />
  )
}

export default SharedListPage
