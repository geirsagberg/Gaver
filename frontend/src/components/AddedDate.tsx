import { Typography } from '@mui/material'
import { DateTime } from 'luxon'

const AddedDate = ({ created }: { created?: string }) => {
  if (!created) return null
  const date = DateTime.fromISO(created).setLocale('nb')
  const format = date.hasSame(DateTime.now(), 'year') ? { day: 'numeric', month: 'short' } as const : DateTime.DATE_MED
  return (
    <Typography variant="caption" color="text.secondary" component="div">
      Lagt til {date.toLocaleString(format)}
    </Typography>
  )
}

export default AddedDate
