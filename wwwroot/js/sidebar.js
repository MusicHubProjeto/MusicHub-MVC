document.addEventListener('DOMContentLoaded', () => {
  const botaoToggle = document.getElementById('toggle-aside');
  const estadoSalvo = localStorage.getItem('musichub_aside_fechado');

  if (estadoSalvo === 'true') {
    document.body.classList.add('aside-fechado');
  }

  if (botaoToggle) {
    botaoToggle.addEventListener('click', () => {
      const estaFechado = document.body.classList.toggle('aside-fechado');
      localStorage.setItem('musichub_aside_fechado', estaFechado);

      if (window.innerWidth <= 768) {
        document.body.classList.toggle('aside-aberta-mobile');
      }
    });
  }
});

// Botão "Buscar" da sidebar: leva o foco para o campo de busca do topo
document.addEventListener('DOMContentLoaded', () => {
  const atalho = document.getElementById('atalho-busca');
  const campo = document.getElementById('campo-busca');

  if (atalho && campo) {
    atalho.addEventListener('click', (e) => {
      e.preventDefault();
      window.scrollTo({ top: 0, behavior: 'smooth' });
      campo.focus();
    });
  }
});
