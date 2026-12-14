// Setas dos carrosséis: funciona para TODO elemento .carrossel da página.
(() => {
  function iniciar(carrossel) {
    if (carrossel.dataset.iniciado) return;
    carrossel.dataset.iniciado = 'true';

    const trilha = carrossel.querySelector('.carrossel-trilha');
    const anterior = carrossel.querySelector('.carrossel-botao.anterior');
    const proximo = carrossel.querySelector('.carrossel-botao.proximo');
    if (!trilha || !anterior || !proximo) return;

    // Desabilita a seta quando chegou no começo/fim
    const atualizar = () => {
      anterior.disabled = trilha.scrollLeft <= 1;
      proximo.disabled = trilha.scrollLeft + trilha.clientWidth >= trilha.scrollWidth - 2;
    };

    // Anda sempre uma "página" de cards inteiros: (largura do card + espaço) x quantos cabem
    const passo = () => {
      const cards = trilha.children;
      if (cards.length < 2) return trilha.clientWidth;
      const cartao = cards[1].offsetLeft - cards[0].offsetLeft;   // largura + espaço entre cards
      const cabem = Math.max(1, Math.floor((trilha.clientWidth + 2) / cartao));
      return cartao * cabem;
    };

    const andar = (sentido) => {
      const alvo = trilha.scrollLeft + sentido * passo();
      trilha.scrollTo({ left: alvo, behavior: 'smooth' });
    };

    anterior.addEventListener('click', () => andar(-1));
    proximo.addEventListener('click', () => andar(1));

    trilha.addEventListener('scroll', atualizar, { passive: true });
    window.addEventListener('resize', atualizar);
    window.addEventListener('load', atualizar);           // depois que as imagens carregam
    carrossel.addEventListener('carrossel:atualizar', atualizar);

    // Reavalia quando o tamanho muda ou quando cards são adicionados (ex.: recentes)
    if ('ResizeObserver' in window) new ResizeObserver(atualizar).observe(trilha);
    if ('MutationObserver' in window) new MutationObserver(atualizar).observe(trilha, { childList: true });

    atualizar();
  }

  const iniciarTodos = () => document.querySelectorAll('.carrossel').forEach(iniciar);

  if (document.readyState === 'loading') document.addEventListener('DOMContentLoaded', iniciarTodos);
  else iniciarTodos();
})();
