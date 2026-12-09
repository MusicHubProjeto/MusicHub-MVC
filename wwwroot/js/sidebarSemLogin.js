document.addEventListener('DOMContentLoaded', () => {
  const botaoToggle = document.getElementById('toggle-aside');
  const estadoSalvo = localStorage.getItem('musichub_aside_fechado');

  if (estadoSalvo === 'true') {
    document.body.classList.add('aside-fechado');
  }

  if (botaoToggle) {
    botaoToggle.addEventListener('click', () => {
      const estaFechado = document.body.classList.toggle('aside-fechado');
      localStorage.setItem('musichub_aside_fechado', String(estaFechado));

      if (window.innerWidth <= 768) {
        document.body.classList.toggle('aside-aberta-mobile');
      }
    });
  }

  // O atalho Buscar leva a pessoa à seção pública de conteúdos.
  const atalhoBusca = document.getElementById('atalho-busca');
  const secaoBusca = document.getElementById('busca');
  if (atalhoBusca && secaoBusca) {
    atalhoBusca.addEventListener('click', (event) => {
      event.preventDefault();
      secaoBusca.scrollIntoView({ behavior: 'smooth', block: 'start' });
    });
  }
});
