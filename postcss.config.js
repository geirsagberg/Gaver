import autoprefixer from 'autoprefixer'
import postcssCustomProperties from 'postcss-custom-properties'
import postcssImport from 'postcss-import'
import postcssNested from 'postcss-nested'
import postcssSimpleVars from 'postcss-simple-vars'

export default {
  plugins: [postcssImport, postcssNested, postcssSimpleVars, postcssCustomProperties, autoprefixer],
}
