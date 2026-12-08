import styles from './Marca.module.css'

export default function Marca() {
    return (
        <div className={styles.brand} aria-label="Sikua Rutas">
            <span className={styles.mark} aria-hidden="true">S</span>
            <span className={styles.name}>
                <strong>Sikua</strong>
                <small>RUTAS</small>
            </span>
        </div>
    )
}