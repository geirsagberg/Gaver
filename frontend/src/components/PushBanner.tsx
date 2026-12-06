import { Alert, Button, Icon, IconButton } from '@mui/material'
import { useActions, useAppState } from '~/overmind'

/** Offers chat notifications at the top of the chat, until turned on or closed. */
const PushBanner = () => {
  const {
    push: { status, bannerHidden },
  } = useAppState()
  const {
    push: { enablePush, hidePushBanner },
  } = useActions()

  if (bannerHidden || (status !== 'off' && status !== 'installRequired')) return null

  const close = (
    <IconButton size="small" color="inherit" onClick={hidePushBanner} aria-label="Lukk">
      <Icon fontSize="small">close</Icon>
    </IconButton>
  )

  return (
    <Alert
      severity="info"
      icon={<Icon>notifications</Icon>}
      sx={{ borderRadius: 0, alignItems: 'center' }}
      action={
        status === 'off' ? (
          <>
            <Button color="inherit" size="small" onClick={enablePush}>
              Slå på
            </Button>
            {close}
          </>
        ) : (
          close
        )
      }>
      {status === 'off'
        ? 'Få varsel om nye meldinger'
        : 'Legg Gaver til på hjemskjermen for å få varsel om nye meldinger'}
    </Alert>
  )
}

export default PushBanner
