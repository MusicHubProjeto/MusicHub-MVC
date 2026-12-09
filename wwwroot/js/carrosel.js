(() => {
  const atualizarCarrossel = (carrossel) => {
    const trilha = carrossel.querySelector('.carrossel-trilha');
    const anterior = carrossel.querySelector('.carrossel-botao.anterior');
    const proximo = carrossel.querySelector('.carrossel-botao.proximo');
    if (!trilha || !anterior || !proximo) return;

    const atualizar = () => {
      anterior.disabled = trilha.scrollLeft <= 1;
      proximo.disabled = trilha.scrollLeft + trilha.clientWidth >= trilha.scrollWidth - 2;
    };
    const passo = () => Math.max(trilha.clientWidth * 0.82, 180);
    anterior.addEventListener('click', () => trilha.scrollBy({ left: -passo(), behavior: 'smooth' }));
    proximo.addEventListener('click', () => trilha.scrollBy({ left: passo(), behavior: 'smooth' }));
    trilha.addEventListener('scroll', atualizar, { passive: true });
    window.addEventListener('resize', atualizar);
    atualizar();
  };

  document.querySelectorAll('.carrossel').forEach(atualizarCarrossel);

  // Histórico demonstrativo no navegador. Quando o player/endpoint real existir,
  // substitua este armazenamento local pelo registro persistente no banco.
  const STORAGE_KEY = 'musichub.tocadosRecentemente.v1';
  const secaoRecentes = document.getElementById('secao-recentes');
  const trilhaRecentes = document.getElementById('trilha-recentes');

  const lerRecentes = () => {
    try { return JSON.parse(localStorage.getItem(STORAGE_KEY) || '[]'); }
    catch { return []; }
  };

  const renderizarRecentes = () => {
    if (!secaoRecentes || !trilhaRecentes) return;
    const itens = lerRecentes();
    trilhaRecentes.innerHTML = '';
    itens.forEach((musica) => {
      const card = document.createElement('article');
      card.className = 'cartao-album';
      const capa = document.createElement('div');
      capa.className = 'capa-album';
      const img = document.createElement('img');
      img.src = musica.cover;
      img.alt = `Capa ${musica.title}`;
      capa.appendChild(img);
      const titulo = document.createElement('h4');
      titulo.textContent = musica.title;
      const artista = document.createElement('p');
      artista.textContent = musica.artist;
      card.append(capa, titulo, artista);
      trilhaRecentes.appendChild(card);
    });
    secaoRecentes.hidden = itens.length === 0;
  };

  document.addEventListener('click', (event) => {
    const botao = event.target.closest('.botao-play-card');
    if (!botao) return;
    const card = botao.closest('.cartao-album');
    if (!card) return;
    const musica = {
      id: card.dataset.trackId,
      title: card.dataset.title || card.querySelector('h4')?.textContent?.trim() || 'Música',
      artist: card.dataset.artist || card.querySelector('p')?.textContent?.trim() || 'Artista',
      cover: card.dataset.cover || card.querySelector('img')?.getAttribute('src') || ''
    };
    if (!musica.id || !musica.cover) return;
    const recentes = lerRecentes().filter((item) => item.id !== musica.id);
    recentes.unshift(musica);
    localStorage.setItem(STORAGE_KEY, JSON.stringify(recentes.slice(0, 12)));
    renderizarRecentes();
    botao.textContent = '✓';
    window.setTimeout(() => { botao.textContent = '▶'; }, 900);
  });

  renderizarRecentes();
})();
