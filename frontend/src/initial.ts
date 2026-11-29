import { lowPoly } from '~/backgrounds/lowPoly'

const background = document.getElementById('background') as HTMLDivElement

generateBackground()

window.addEventListener('resize', generateBackground)

function generateBackground() {
  background.replaceChildren(lowPoly(window.innerWidth, window.innerHeight))
}
