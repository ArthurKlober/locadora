# 🎬 Locadora - C#

Projeto desenvolvido em **C#** com o objetivo de praticar conceitos de **Programação Orientada a Objetos (POO)**, aplicando criação de classes, namespaces, listas e relacionamento bidirecional entre objetos.

> 🚧 **Projeto em desenvolvimento**
>
> Este projeto ainda não está finalizado. Novas funcionalidades, melhorias na estrutura do código e novos conceitos de orientação a objetos poderão ser adicionados conforme o avanço dos estudos.

## 📌 Sobre o projeto

O projeto consiste na modelagem de um sistema para gerenciamento de filmes e artistas, simulando uma estrutura básica utilizada por uma locadora.

Durante o desenvolvimento, foram aplicados conceitos de organização de código utilizando namespaces, criação de entidades relacionadas e manutenção da consistência entre objetos, garantindo que as informações permaneçam sincronizadas.

---

## 🎯 Funcionalidades desenvolvidas

A aplicação contempla a criação das seguintes estruturas:

- Cadastro de filmes contendo:
  - Título;
  - Duração;
  - Elenco.

- Cadastro de artistas contendo:
  - Nome;
  - Idade;
  - Lista de filmes em que participou.

- Instanciação de filmes e armazenamento em uma coleção;
- Exibição das informações dos filmes no console;
- Associação entre filmes e artistas de forma consistente.

---

## 🏗️ Estrutura do projeto

O projeto possui as seguintes entidades principais:

### 🎥 Classe `Filme`

Representa um filme dentro do sistema.

Possui informações como:

- Título;
- Duração;
- Elenco.

Também é responsável por manter o relacionamento com os artistas participantes do filme.

---

### 🎭 Classe `Artista`

Representa um artista que atua em filmes.

Possui informações como:

- Nome;
- Idade;
- Lista de filmes em que participou.

A classe mantém o relacionamento com os filmes em que o artista atua.

---

## 🔗 Relacionamento entre as classes

As classes `Filme` e `Artista` foram desenvolvidas para manter um relacionamento bidirecional.

Sempre que um artista é associado a um filme, o filme também é automaticamente adicionado à lista de filmes daquele artista, garantindo a consistência dos dados e evitando relacionamentos incompletos entre as entidades.

---
