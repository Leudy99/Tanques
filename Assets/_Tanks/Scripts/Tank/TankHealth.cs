using UnityEngine;
using UnityEngine.UI;

namespace Tanks.Complete
{
    public class TankHealth : MonoBehaviour
    {
        public float m_StartingHealth = 100f;               
        [Header("UI (optional Slider / required Fill Image for Ring)")]
        public Slider m_Slider;                             
        public Image m_FillImage;                           
        public Color m_FullHealthColor = Color.green;        
        public Color m_ZeroHealthColor = Color.red;          

        [Header("Explosion")]
        public GameObject m_ExplosionPrefab;                

        [HideInInspector] public bool m_HasShield;          

        private AudioSource m_ExplosionAudio;               
        private ParticleSystem m_ExplosionParticles;        
        private float m_CurrentHealth;                      
        private bool m_Dead;                                
        private float m_ShieldValue;
        private bool m_IsInvincible;

        private void Awake()
        {
            if (m_ExplosionPrefab != null)
            {
                m_ExplosionParticles = Instantiate(m_ExplosionPrefab).GetComponent<ParticleSystem>();
                m_ExplosionAudio = m_ExplosionParticles.GetComponent<AudioSource>();
                m_ExplosionParticles.gameObject.SetActive(false);
            }

            if (m_Slider != null)
                m_Slider.maxValue = m_StartingHealth;
        }

        private void OnDestroy()
        {
            if (m_ExplosionParticles != null)
                Destroy(m_ExplosionParticles.gameObject);
        }

        private void OnEnable()
        {
            m_CurrentHealth = m_StartingHealth;
            m_Dead = false;
            m_HasShield = false;
            m_ShieldValue = 0;
            m_IsInvincible = false;

            SetHealthUI();
        }

        public void TakeDamage(float amount)
        {
            if (m_IsInvincible) return;

            m_CurrentHealth -= amount * (1 - m_ShieldValue);
            SetHealthUI();

            if (m_CurrentHealth <= 0f && !m_Dead)
                OnDeath();
        }

        public void IncreaseHealth(float amount)
        {
            m_CurrentHealth = Mathf.Min(m_CurrentHealth + amount, m_StartingHealth);
            SetHealthUI();
        }

        public void ToggleShield(float shieldAmount)
        {
            m_HasShield = !m_HasShield;
            m_ShieldValue = m_HasShield ? shieldAmount : 0f;
        }

        public void ToggleInvincibility()
        {
            m_IsInvincible = !m_IsInvincible;
        }

        private void SetHealthUI()
        {
            m_CurrentHealth = Mathf.Clamp(m_CurrentHealth, 0f, m_StartingHealth);

            float ratio = (m_StartingHealth <= 0f) ? 0f : (m_CurrentHealth / m_StartingHealth);

            if (m_Slider != null)
                m_Slider.value = m_CurrentHealth;

            if (m_FillImage != null)
            {
                m_FillImage.fillAmount = ratio;

                m_FillImage.color = Color.Lerp(m_ZeroHealthColor, m_FullHealthColor, ratio);
            }
        }

        private void OnDeath()
        {
            m_Dead = true;

            if (m_ExplosionParticles != null)
            {
                m_ExplosionParticles.transform.position = transform.position;
                m_ExplosionParticles.gameObject.SetActive(true);
                m_ExplosionParticles.Play();
            }

            if (m_ExplosionAudio != null)
                m_ExplosionAudio.Play();

            gameObject.SetActive(false);
        }
    }
}