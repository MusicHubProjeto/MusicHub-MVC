// Mostra a foto escolhida dentro do círculo antes de salvar (mesma ideia do Bibliotec)
(function () {
  var input = document.getElementById('foto');
  var campo = document.getElementById('campo-foto');
  if (!input || !campo) return;

  input.addEventListener('change', function () {
    var arquivo = input.files && input.files[0];
    if (!arquivo) return;

    var url = URL.createObjectURL(arquivo);
    var img = document.getElementById('foto-atual');
    if (!img) {
      var iniciais = document.getElementById('foto-iniciais');
      if (iniciais) iniciais.remove();
      img = document.createElement('img');
      img.id = 'foto-atual';
      img.className = 'foto-atual';
      img.alt = 'Nova foto';
      campo.insertBefore(img, campo.firstChild);
    }
    img.src = url;

    var nome = document.getElementById('nome-arquivo');
    if (nome) nome.textContent = arquivo.name;

    // escolher uma foto nova desmarca "remover"
    var remover = document.querySelector('input[name="RemoverFoto"][type="checkbox"]');
    if (remover) remover.checked = false;
  });
})();
