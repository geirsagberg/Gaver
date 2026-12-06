import { Box, Button, colors, TextField, Typography } from '@mui/material'
import classNames from 'classnames'
import { useEffect, useState } from 'react'
import { Center } from '~/components'
import Loading from '~/components/Loading'
import { useActions, useAppState } from '~/overmind'
import { loadSettings } from '~/utils/appSettings'

/** Fake mode (`bun start:fake`): log in as any name, such as one created by `bun seed:fake`. */
const FakeLogin = ({ logIn }: { logIn: (name: string) => void }) => {
  const [name, setName] = useState('Bob')
  return (
    <Box
      component="form"
      onSubmit={(e) => {
        e.preventDefault()
        if (name.trim()) logIn(name.trim())
      }}
      sx={{ display: 'flex', gap: 1, alignItems: 'center', margin: '1rem 0 2rem' }}>
      <TextField size="small" label="Logg inn som" value={name} onChange={(e) => setName(e.target.value)} autoFocus />
      <Button type="submit" color="primary" variant="contained">
        Logg inn
      </Button>
    </Box>
  )
}

const LoginPage = () => {
  const {
    auth: { isLoggingIn },
  } = useAppState()
  const {
    auth: { logIn },
  } = useActions()
  const [fake, setFake] = useState<boolean>()
  useEffect(() => {
    loadSettings().then((settings) => setFake(settings?.fake ?? false))
  }, [])

  return isLoggingIn || fake === undefined ? (
    <Loading />
  ) : (
    <Center>
      <Typography variant="h1">Gaver</Typography>
      <Typography variant="subtitle1">Lag og del din ønskeliste</Typography>
      {fake ? (
        <FakeLogin logIn={logIn} />
      ) : (
        <Button
          color="primary"
          variant="contained"
          sx={{
            margin: '1rem 0 2rem',
          }}
          onClick={() => logIn()}>
          Logg inn
        </Button>
      )}
      <span
        style={{
          color: colors.amber[600],
          fontSize: 80,
        }}
        className={classNames('icon-gift')}
      />
    </Center>
  )
}

export default LoginPage
