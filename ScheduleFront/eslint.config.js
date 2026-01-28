import vuetify from 'eslint-config-vuetify'

export default [
  ...vuetify(),
  {
    rules: {
      'vue/no-multiple-template-root': 'off'
    }
  }
]