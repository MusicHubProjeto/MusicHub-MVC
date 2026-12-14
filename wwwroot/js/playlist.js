document.addEventListener('DOMContentLoaded', () => {
  const caixa = document.getElementById('busca-playlist');
  if (!caixa) return;

  const capaValida = (src) =>
    typeof src === 'string' && (src.startsWith('/') || src.startsWith('https://'));

  const campo = document.getElementById('campo-busca-playlist');
  const lista = document.getElementById('lista-busca-playlist');
  const token = document.querySelector('input[name="__RequestVerificationToken"]').value;

  const idPlaylist = caixa.dataset.idPlaylist;
  const urlBuscar = caixa.dataset.urlBuscar;
  const urlAdicionar = caixa.dataset.urlAdicionar;

  let timer;
  let contador = 0;

  const fechar = () => { lista.hidden = true; };

  async function adicionar(idMusica) {
    const corpo = new URLSearchParams({
      idPlaylist: idPlaylist,
      idMusica: idMusica,
      __RequestVerificationToken: token
    });

    try {
      // "manual" não segue o redirect, assim a mensagem de sucesso (TempData) aparece depois do reload
      const resp = await fetch(urlAdicionar, { method: 'POST', body: corpo, redirect: 'manual' });
      if (resp.ok || resp.type === 'opaqueredirect') location.reload();
    } catch {
      fechar();
    }
  }

  function criarItem(m) {
    const li = document.createElement('li');

    const btn = document.createElement('button');
    btn.type = 'button';
    btn.className = 'item-busca';
    btn.disabled = m.jaAdicionada;

    const nota = document.createElement('div');
    nota.className = 'miniatura-musica';

    if (capaValida(m.capa)) {
      const img = document.createElement('img');
      img.src = m.capa;
      img.alt = 'Capa de ' + m.titulo;
      nota.appendChild(img);
    } else {
      nota.innerHTML = '<svg viewBox="0 0 24 24" fill="currentColor"><path d="M12 3v10.55A4 4 0 1 0 14 17V7h4V3h-6z"/></svg>';
    }

    const texto = document.createElement('div');
    texto.className = 'texto-busca';
    const titulo = document.createElement('strong');
    titulo.textContent = m.titulo;
    const artista = document.createElement('span');
    artista.textContent = m.artista;
    texto.append(titulo, artista);

    btn.append(nota, texto);

    if (m.jaAdicionada) {
      const acao = document.createElement('em');
      acao.className = 'acao-busca';
      acao.textContent = 'Já está aqui';
      btn.appendChild(acao);
    } else {
      btn.addEventListener('click', () => adicionar(m.id));
    }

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
      const url = urlBuscar + '?idPlaylist=' + idPlaylist + '&termo=' + encodeURIComponent(termo);
      const resp = await fetch(url);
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

  campo.addEventListener('keydown', (e) => {
    if (e.key === 'Enter') e.preventDefault();
  });

  campo.addEventListener('focus', () => {
    if (lista.children.length > 0) lista.hidden = false;
  });

  document.addEventListener('click', (e) => {
    if (!e.target.closest('#busca-playlist')) fechar();
  });

  document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') fechar();
  });
});