(function () {
  const input = document.getElementById('foto');
  const campo = document.getElementById('campo-foto');
  const nomeArquivo = document.getElementById('nome-arquivo');
  if (!input || !campo) return;

  input.addEventListener('change', function () {
    const arquivo = input.files[0];

    if (!arquivo) {
      nomeArquivo.textContent = '';
      return;
    }

    nomeArquivo.textContent = arquivo.name;

    let img = document.getElementById('foto-atual');

    // sem foto ainda: troca o círculo das iniciais por uma imagem
    if (!img) {
      img = document.createElement('img');
      img.id = 'foto-atual';
      img.className = 'foto-atual';
      img.alt = 'Prévia da foto';

      const iniciais = document.getElementById('foto-iniciais');
      if (iniciais) iniciais.replaceWith(img);
      else campo.prepend(img);
    }

    img.src = URL.createObjectURL(arquivo);
  });
})();