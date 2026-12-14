// ===== SIDEBAR =====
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


// ===== TOCADOS RECENTEMENTE =====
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
   
  });

  desenhar();
})();


// ===== BUSCA =====
document.addEventListener('DOMContentLoaded', () => {
  const campo = document.getElementById('campo-busca');
  const lista = document.getElementById('lista-busca');
  if (!campo || !lista) return;

  let timer;
  let contador = 0;

  const fechar = () => { lista.hidden = true; };

  const capaValida = (src) =>
    typeof src === 'string' && (src.startsWith('/') || src.startsWith('https://'));

  function criarItem(m) {
    const li = document.createElement('li');

    const btn = document.createElement('button');
    btn.type = 'button';
    btn.className = 'item-busca';
    btn.setAttribute('data-play', '');
    btn.dataset.id = m.id;
    btn.dataset.titulo = m.titulo;
    btn.dataset.artista = m.artista;
    btn.dataset.capa = m.capa;

    if (capaValida(m.capa)) {
      const img = document.createElement('img');
      img.src = m.capa;
      img.alt = 'Capa de ' + m.titulo;
      btn.appendChild(img);
    }

    const texto = document.createElement('div');
    const titulo = document.createElement('strong');
    titulo.textContent = m.titulo;
    const artista = document.createElement('span');
    artista.textContent = m.artista;
    texto.append(titulo, artista);

    btn.appendChild(texto);
    li.appendChild(btn);
    return li;
  }

  function desenhar(musicas) {
    if (musicas.length === 0) {
      const vazio = document.createElement('li');
      vazio.className = 'busca-vazia';
      vazio.textContent = 'Nenhuma música encontrada.';
      lista.replaceChildren(vazio);
    } else {
      lista.replaceChildren(...musicas.map(criarItem));
    }
    lista.hidden = false;
  }

  async function buscar(termo) {
    const minha = ++contador;
    try {
      const resp = await fetch('/Home/Sugestoes?termo=' + encodeURIComponent(termo));
      if (!resp.ok) return;
      const dados = await resp.json();
      if (minha !== contador) return;
      desenhar(dados);
    } catch {
      fechar();
    }
  }

  campo.addEventListener('input', () => {
    clearTimeout(timer);
    const termo = campo.value.trim();

    if (termo.length < 2) {
      contador++;
      fechar();
      return;
    }
    timer = setTimeout(() => buscar(termo), 250);
  });

  campo.addEventListener('focus', () => {
    if (lista.children.length > 0) lista.hidden = false;
  });

  document.addEventListener('click', (e) => {
    if (!e.target.closest('.busca-wrapper') || e.target.closest('.item-busca')) fechar();
  });

  document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') fechar();
  });
});