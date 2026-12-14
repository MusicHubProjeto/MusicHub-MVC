// "Tocados recentemente": toda vez que a pessoa clica num botão [data-play],
// a música entra no começo da lista. Fica salva no navegador (localStorage).
// Quando houver player/endpoint real, troque o localStorage por uma chamada ao servidor.
(() => {
  const CHAVE = 'musichub_tocados_recentemente';
  const MAXIMO = 12;

  const carrossel = document.getElementById('carrossel-recentes');
  const trilha = document.getElementById('trilha-recentes');
  const vazio = document.getElementById('recentes-vazio');
  if (!carrossel || !trilha) return;

  const ler = () => {
    try {
      const lista = JSON.parse(localStorage.getItem(CHAVE) || '[]');
      return Array.isArray(lista) ? lista : [];
    } catch { return []; }
  };

  const salvar = (lista) => {
    try { localStorage.setItem(CHAVE, JSON.stringify(lista)); } catch { /* navegador bloqueou: segue só na memória */ }
  };

  // só aceita imagens do próprio site ou https (evita "javascript:" em src)
  const capaValida = (src) => typeof src === 'string' && (src.startsWith('/') || src.startsWith('https://'));

  function criarCard(m, novo) {
    const card = document.createElement('article');
    card.className = 'cartao-horizontal' + (novo ? ' cartao-novo' : '');

    const img = document.createElement('img');
    img.src = m.capa;
    img.alt = 'Capa de ' + m.titulo;

    const info = document.createElement('div');
    info.className = 'info-horizontal';
    const h4 = document.createElement('h4');
    h4.textContent = m.titulo;
    const p = document.createElement('p');
    p.textContent = m.artista;
    info.append(h4, p);

    card.append(img, info);
    return card;
  }

  function desenhar(novoId) {
    const lista = ler().filter((m) => m && capaValida(m.capa));
    trilha.replaceChildren(...lista.map((m) => criarCard(m, m.id === novoId)));

    carrossel.hidden = lista.length === 0;
    if (vazio) vazio.hidden = lista.length > 0;

    trilha.scrollTo({ left: 0, behavior: 'smooth' });
    carrossel.dispatchEvent(new Event('carrossel:atualizar'));
  }

  let aviso;
  function toast(texto) {
    if (!aviso) {
      aviso = document.createElement('div');
      aviso.className = 'toast-musichub';
      aviso.setAttribute('role', 'status');
      document.body.appendChild(aviso);
    }
    aviso.textContent = texto;
    aviso.classList.add('visivel');
    clearTimeout(aviso._t);
    aviso._t = setTimeout(() => aviso.classList.remove('visivel'), 2200);
  }

  document.addEventListener('click', (e) => {
    const botao = e.target.closest('[data-play]');
    if (!botao) return;

    const m = {
      id: botao.dataset.id,
      titulo: botao.dataset.titulo,
      artista: botao.dataset.artista,
      capa: botao.dataset.capa
    };
    if (!m.id || !m.titulo || !capaValida(m.capa)) return;

    // tira a música se já estava na lista e coloca no começo
    const lista = [m, ...ler().filter((x) => x && x.id !== m.id)].slice(0, MAXIMO);
    salvar(lista);
    desenhar(m.id);
    toast('"' + m.titulo + '" foi adicionada em Tocados recentemente');
  });

  desenhar();
})();
