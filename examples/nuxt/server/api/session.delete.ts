export default defineEventHandler((event) => {
  deleteCookie(event, 'session-user')

  return { userName: null }
})
