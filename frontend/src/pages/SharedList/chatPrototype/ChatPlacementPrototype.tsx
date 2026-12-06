// PROTOTYPE: throwaway. Mounts the chat placement variants on the shared list page (development only).
import { Box, Icon, IconButton, Tooltip, Typography } from '@mui/material'
import { ReactNode, useEffect } from 'react'
import { PrototypeSwitcher, useVariant } from '~/components/PrototypeSwitcher'
import { VariantA, VariantB, VariantC, VariantD } from './ChatPlacementVariants'
import { usePrototypeChat } from './usePrototypeChat'

const variants = { A: VariantA, B: VariantB, C: VariantC, D: VariantD }
const keys = Object.keys(variants) as (keyof typeof variants)[]

export const ChatPlacementPrototype = ({ list }: { list: ReactNode }) => {
  const [variant, setVariant] = useVariant(keys)
  const chat = usePrototypeChat()
  const { setOpen } = chat
  useEffect(() => setOpen(false), [variant])

  const Variant = variants[variant as keyof typeof variants]
  return (
    <>
      <Variant chat={chat} list={list} />
      <PrototypeSwitcher
        variants={keys.map((key) => ({ key, label: variants[key].label }))}
        current={variant}
        onChange={setVariant}>
        <Box sx={{ borderLeft: '1px solid #444', pl: 1, ml: 0.5, display: 'flex', alignItems: 'center' }}>
          <Typography variant="caption" sx={{ fontFamily: 'inherit' }}>
            {chat.unread} ulest
          </Typography>
          <Tooltip title="Simuler innkommende melding">
            <IconButton size="small" color="inherit" onClick={chat.simulateIncoming}>
              <Icon fontSize="small">add_comment</Icon>
            </IconButton>
          </Tooltip>
        </Box>
      </PrototypeSwitcher>
    </>
  )
}
