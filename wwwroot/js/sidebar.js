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