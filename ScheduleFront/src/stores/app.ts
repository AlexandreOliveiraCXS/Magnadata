// Utilities
import { defineStore } from 'pinia'

export const useAppStore = defineStore('app', {
  state: () => ({
    isLoggedIn: localStorage.getItem('isLoggedIn') === 'true',
    name: localStorage.getItem('name') || "",
    email: localStorage.getItem('email') || "",
    id: Number(localStorage.getItem('id')) || 0,
  }),
  actions: {
    setUserLoginState({ name, email, id } : { name?: string; email?: string; id?: number } = {}) {
      this.isLoggedIn = true
      this.name = name ?? this.name
      this.email = email ?? this.email
      this.id = id ?? this.id

      localStorage.setItem('isLoggedIn', 'true')
      localStorage.setItem('name', this.name)
      localStorage.setItem('email', this.email)
      localStorage.setItem('id', String(this.id))
    },
    logout() {
      this.isLoggedIn = false
      this.name = ""
      this.email = ""
      this.id = 0
      
      localStorage.removeItem('isLoggedIn')
      localStorage.removeItem('name')
      localStorage.removeItem('email')
      localStorage.removeItem('id')
    }
  }
})
