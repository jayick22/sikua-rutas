import type { ReactNode } from 'react'
import { Home, Map, Users } from 'lucide-react'
import Marca from './Marca'
import styles from './AppLayout.module.css'

interface AppLayoutProps {
  children: ReactNode
}

export default function AppLayout({ children }: AppLayoutProps) {
  return (
    <div className={styles.app}>
      <aside className={styles.sidebar} aria-label="Navegación principal">
        <div className={styles.sidebarBrand}><Marca /></div>

        <p className={styles.navHeading}>CONSULTA</p>
        <nav className={styles.sidebarNav}>
          <button className={`${styles.navItem} ${styles.active}`} type="button" aria-current="page">
            <Home size={19} aria-hidden="true" />
            <span>Inicio</span>
          </button>
          <button className={styles.navItem} type="button" disabled title="El mapa se agregará en otro incremento">
            <Map size={19} aria-hidden="true" />
            <span>Mapa</span>
          </button>
          <button className={styles.navItem} type="button" disabled title="El directorio se agregará en otro incremento">
            <Users size={19} aria-hidden="true" />
            <span>Comunidades</span>
          </button>
        </nav>

        <div className={styles.sidebarNote}>
          <strong>Recorridos conocidos</strong>
          <p>Consulta rutas registradas manualmente para el territorio.</p>
        </div>
      </aside>

      <div className={styles.content}>
        <header className={styles.header}>
          <span className={styles.headerTitle}>Consulta de rutas</span>
          <span className={styles.publicLabel}>Consulta pública</span>
        </header>

        <main className={styles.main}>{children}</main>

        <nav className={styles.mobileNav} aria-label="Navegación inferior">
          <button className={`${styles.mobileNavItem} ${styles.mobileActive}`} type="button" aria-current="page">
            <Home size={20} aria-hidden="true" />
            <span>Inicio</span>
          </button>
          <button className={styles.mobileNavItem} type="button" disabled title="El mapa se agregará en otro incremento">
            <Map size={20} aria-hidden="true" />
            <span>Mapa</span>
          </button>
          <button className={styles.mobileNavItem} type="button" disabled title="El directorio se agregará en otro incremento">
            <Users size={20} aria-hidden="true" />
            <span>Comunidades</span>
          </button>
        </nav>
      </div>
    </div>
  )
}