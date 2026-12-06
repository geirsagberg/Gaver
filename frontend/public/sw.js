// Shows chat notifications. Nothing else: the app has no offline mode.
// The server skips people who have the chat open, so every push is shown, as Safari requires.

// Messages that arrive together update the same notification one at a time, so the count adds up.
let updates = Promise.resolve()

self.addEventListener('push', (event) => {
  const message = event.data.json()
  updates = updates.catch(() => {}).then(() => show(message))
  event.waitUntil(updates)
})

const show = async ({ title, body, tag, url }) => {
  // One notification per list: a new message replaces the last one and counts up.
  const [previous] = await self.registration.getNotifications({ tag })
  const count = (previous?.data?.count ?? 0) + 1
  await self.registration.showNotification(title, {
    body: count > 1 ? `${count} nye meldinger` : body,
    tag,
    renotify: true,
    icon: '/images/icon192x192.png',
    data: { url, count },
  })
}

self.addEventListener('notificationclick', (event) => {
  event.notification.close()
  event.waitUntil(open(event.notification.data.url))
})

const open = async (url) => {
  const [existing] = await self.clients.matchAll({ type: 'window' })
  if (existing) {
    await existing.focus()
    return existing.navigate(url)
  }
  return self.clients.openWindow(url)
}
