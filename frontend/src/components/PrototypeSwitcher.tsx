// PROTOTYPE: throwaway. Floating bar to flip between UI variants via `?variant=`. Only rendered in development.
import { Box, Icon, IconButton, Typography } from '@mui/material'
import { ReactNode, useEffect, useState } from 'react'

export const useVariant = (keys: string[]) => {
  const [variant, setVariantState] = useState(() => {
    const fromUrl = new URLSearchParams(location.search).get('variant')
    return fromUrl && keys.includes(fromUrl) ? fromUrl : keys[0]
  })
  const setVariant = (v: string) => {
    const url = new URL(location.href)
    url.searchParams.set('variant', v)
    history.replaceState(history.state, '', url)
    setVariantState(v)
  }
  return [variant, setVariant] as const
}

export const PrototypeSwitcher = ({
  variants,
  current,
  onChange,
  children,
}: {
  variants: { key: string; label: string }[]
  current: string
  onChange: (key: string) => void
  children?: ReactNode
}) => {
  const index = variants.findIndex((v) => v.key === current)
  const step = (delta: number) => onChange(variants[(index + delta + variants.length) % variants.length].key)

  useEffect(() => {
    const onKey = (e: KeyboardEvent) => {
      const target = e.target as HTMLElement
      if (target.closest('input, textarea, [contenteditable]')) return
      if (e.key === 'ArrowLeft') step(-1)
      if (e.key === 'ArrowRight') step(1)
    }
    window.addEventListener('keydown', onKey)
    return () => window.removeEventListener('keydown', onKey)
  })

  return (
    <Box
      sx={{
        position: 'fixed',
        right: 8,
        top: { xs: 11, sm: 15 },
        zIndex: 2000,
        display: 'flex',
        alignItems: 'center',
        gap: 0.5,
        px: 0.5,
        py: 0.25,
        borderRadius: 99,
        bgcolor: '#111',
        color: '#fff',
        boxShadow: 6,
        whiteSpace: 'nowrap',
        fontFamily: 'monospace',
      }}>
      <IconButton size="small" color="inherit" onClick={() => step(-1)} aria-label="Forrige variant">
        <Icon fontSize="small">chevron_left</Icon>
      </IconButton>
      <Typography variant="caption" sx={{ fontFamily: 'inherit' }}>
        {current}
        <Box component="span" sx={{ display: { xs: 'none', md: 'inline' } }}>
          {' · '}
          {variants[index]?.label}
        </Box>
      </Typography>
      <IconButton size="small" color="inherit" onClick={() => step(1)} aria-label="Neste variant">
        <Icon fontSize="small">chevron_right</Icon>
      </IconButton>
      {children}
    </Box>
  )
}
