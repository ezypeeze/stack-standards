// The only place with raw colours and sizes: components read these through makeStyles.
export type Colors = Record<
  'background' | 'border' | 'danger' | 'muted' | 'onPrimary' | 'primary' | 'surface' | 'text',
  string
>

export const palette: Record<'dark' | 'light', Colors> = {
  light: {
    background: '#ffffff',
    border: '#d4d4d8',
    danger: '#b91c1c',
    muted: '#52525b',
    onPrimary: '#ffffff',
    primary: '#047857',
    surface: '#f4f4f5',
    text: '#18181b',
  },
  dark: {
    background: '#09090b',
    border: '#3f3f46',
    danger: '#f87171',
    muted: '#a1a1aa',
    onPrimary: '#022c22',
    primary: '#34d399',
    surface: '#18181b',
    text: '#fafafa',
  },
}

export const spacing = { xs: 4, sm: 8, md: 12, lg: 16, xl: 24 } as const

export const fontSize = { sm: 14, md: 16, lg: 20, xl: 24 } as const

// The smallest touch target, in points.
export const minTarget = 44
