// A demo sign-in: a real one checks credentials and sets a signed, httpOnly session cookie.
export default defineEventHandler((event) => {
  setCookie(event, 'session-user', 'Demo', {
    httpOnly: true,
    sameSite: 'lax',
    secure: !import.meta.dev,
  })

  return { userName: 'Demo' }
})
