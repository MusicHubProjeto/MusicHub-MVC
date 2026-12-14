document.addEventListener('DOMContentLoaded', () => {
  const LIMITE_AUDIO = 50 * 1024 * 1024; // 50 MB
  const LIMITE_CAPA = 5 * 1024 * 1024;   // 5 MB

  // 1. Controle do menu lateral retrátil
  const botaoToggle = document.getElementById('toggle-aside');
  const estadoSalvo = localStorage.getItem('musichub_admin_aside_fechado');

  if (estadoSalvo === 'true') {
    document.body.classList.add('aside-fechado');
  }

  if (botaoToggle) {
    botaoToggle.addEventListener('click', () => {
      const fechado = document.body.classList.toggle('aside-fechado');
      localStorage.setItem('musichub_admin_aside_fechado', fechado);
    });
  }

  const formatarTamanho = (bytes) => {
    if (bytes >= 1024 * 1024) return `${(bytes / (1024 * 1024)).toFixed(1).replace('.', ',')} MB`;
    return `${Math.max(1, Math.round(bytes / 1024))} KB`;
  };

  // Permite arrastar e soltar arquivos sobre a zona de upload
  const habilitarArrastar = (zona, input) => {
    if (!zona || !input) return;

    ['dragenter', 'dragover'].forEach((evento) => {
      zona.addEventListener(evento, (e) => {
        e.preventDefault();
        zona.classList.add('arrastando');
      });
    });

    ['dragleave', 'drop'].forEach((evento) => {
      zona.addEventListener(evento, (e) => {
        e.preventDefault();
        zona.classList.remove('arrastando');
      });
    });

    zona.addEventListener('drop', (e) => {
      if (e.dataTransfer && e.dataTransfer.files.length > 0) {
        input.files = e.dataTransfer.files;
        input.dispatchEvent(new Event('change'));
      }
    });
  };

  // 2. Arquivo de áudio (valida tipo e 50 MB, mostra o nome e lê a duração)
  const zonaAudio = document.getElementById('zona-upload-audio');
  const inputAudio = document.getElementById('input-audio');
  const tituloAudio = document.getElementById('audio-titulo');
  const detalheAudio = document.getElementById('audio-detalhe');
  const erroAudio = document.getElementById('erro-audio');
  const campoDuracao = document.getElementById('duracao-segundos');

  const textoPadraoTitulo = tituloAudio ? tituloAudio.textContent : '';
  const textoPadraoDetalhe = detalheAudio ? detalheAudio.textContent : '';

  const limparAudio = () => {
    if (inputAudio) inputAudio.value = '';
    if (campoDuracao) campoDuracao.value = '';
    if (zonaAudio) zonaAudio.classList.remove('com-arquivo');
    if (tituloAudio) tituloAudio.textContent = textoPadraoTitulo;
    if (detalheAudio) detalheAudio.textContent = textoPadraoDetalhe;
  };

  if (inputAudio) {
    habilitarArrastar(zonaAudio, inputAudio);

    inputAudio.addEventListener('change', () => {
      const arquivo = inputAudio.files[0];
      if (erroAudio) erroAudio.textContent = '';
      if (!arquivo) return;

      const extensaoValida = /\.(mp3|wav|flac)$/i.test(arquivo.name);
      if (!extensaoValida) {
        limparAudio();
        if (erroAudio) erroAudio.textContent = 'Formato inválido. Envie um arquivo MP3, WAV ou FLAC.';
        return;
      }

      if (arquivo.size > LIMITE_AUDIO) {
        limparAudio();
        if (erroAudio) erroAudio.textContent = 'O arquivo de áudio deve ter no máximo 50 MB.';
        return;
      }

      zonaAudio.classList.add('com-arquivo');
      tituloAudio.textContent = arquivo.name;
      detalheAudio.textContent = `${formatarTamanho(arquivo.size)} • Clique para trocar o arquivo`;

      // Lê a duração real do áudio para enviar junto com o formulário
      if (campoDuracao) {
        campoDuracao.value = '';
        const url = URL.createObjectURL(arquivo);
        const leitor = new Audio();
        leitor.preload = 'metadata';
        leitor.addEventListener('loadedmetadata', () => {
          if (isFinite(leitor.duration) && leitor.duration > 0) {
            campoDuracao.value = Math.round(leitor.duration);
          }
          URL.revokeObjectURL(url);
        });
        leitor.addEventListener('error', () => URL.revokeObjectURL(url));
        leitor.src = url;
      }
    });
  }

  // 3. Capa do lançamento (valida JPG/PNG e 5 MB e mostra a pré-visualização)
  const zonaCapa = document.getElementById('zona-upload-capa');
  const inputCapa = document.getElementById('input-capa');
  const previewCapa = document.getElementById('preview-capa');
  const placeholderCapa = document.getElementById('placeholder-capa');
  const erroCapa = document.getElementById('erro-capa');

  if (inputCapa && previewCapa && placeholderCapa) {
    habilitarArrastar(zonaCapa, inputCapa);

    inputCapa.addEventListener('change', () => {
      const arquivo = inputCapa.files[0];
      if (erroCapa) erroCapa.textContent = '';
      if (!arquivo) return;

      const tipoValido = ['image/jpeg', 'image/png'].includes(arquivo.type);
      if (!tipoValido) {
        inputCapa.value = '';
        if (erroCapa) erroCapa.textContent = 'A capa deve ser uma imagem JPG ou PNG.';
        return;
      }

      if (arquivo.size > LIMITE_CAPA) {
        inputCapa.value = '';
        if (erroCapa) erroCapa.textContent = 'A capa deve ter no máximo 5 MB.';
        return;
      }

      previewCapa.src = URL.createObjectURL(arquivo);
      previewCapa.classList.remove('oculto');
      placeholderCapa.classList.add('oculto');
      zonaCapa.classList.add('com-arquivo');
    });
  }

  // 4. Envio do formulário (o POST real é tratado pelo MusicaController.Criar)
  const formNovaMusica = document.getElementById('form-nova-musica');
  if (formNovaMusica) {
    formNovaMusica.addEventListener('submit', (e) => {
      // O arquivo de áudio é obrigatório (o input é oculto, então validamos aqui)
      if (inputAudio && inputAudio.files.length === 0) {
        e.preventDefault();
        if (erroAudio) erroAudio.textContent = 'Selecione o arquivo de áudio da música.';
        if (zonaAudio) zonaAudio.scrollIntoView({ behavior: 'smooth', block: 'center' });
        return;
      }

      const botaoCadastrar = formNovaMusica.querySelector('.botao-cadastrar');
      if (botaoCadastrar) {
        botaoCadastrar.disabled = true;
        botaoCadastrar.textContent = 'Cadastrando...';
      }
    });
  }
});