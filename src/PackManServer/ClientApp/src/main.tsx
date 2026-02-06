import { StrictMode } from 'react'
import { createRoot } from 'react-dom/client'
import { BrowserRouter } from 'react-router-dom'
import App from './App.tsx'

import "./assets/styles/main.css"


const baseUrl = document
    .getElementsByTagName('base')[0]
    .getAttribute('href') as string


createRoot(document.getElementById('root')!).render(
    <StrictMode>
        <BrowserRouter basename={baseUrl}>
            <App />
        </BrowserRouter>
  </StrictMode>
)
