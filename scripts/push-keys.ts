// Makes a VAPID key pair and stores it in the web project's user secrets, so push works locally.
// Run once with `bun push:keys`, then restart the backend.
import { generateKeyPairSync } from 'node:crypto'
import { spawnSync } from 'node:child_process'

const { privateKey } = generateKeyPairSync('ec', { namedCurve: 'prime256v1' })
const { x, y, d } = privateKey.export({ format: 'jwk' })
const publicKey = Buffer.concat([Buffer.from([4]), Buffer.from(x!, 'base64url'), Buffer.from(y!, 'base64url')])

const setSecret = (name: string, value: string) => {
  const result = spawnSync('dotnet', ['user-secrets', 'set', name, value, '--project', 'src/Gaver.Web'], {
    stdio: ['ignore', 'ignore', 'inherit'],
  })
  if (result.status !== 0) process.exit(result.status ?? 1)
}

setSecret('push:PublicKey', publicKey.toString('base64url'))
setSecret('push:PrivateKey', d!)
console.log('Stored push keys in user secrets. Restart the backend to use them.')
