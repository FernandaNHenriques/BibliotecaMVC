using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using P1504_MVCBiblio3_PROG21.Data;
using P1504_MVCBiblio3_PROG21.Models;

namespace P1504_MVCBiblio3_PROG21.Controllers
{
    public class RequisicaoController : Controller
    {
        private readonly P1504_MVCBiblio3_PROG21Context _context;

        public RequisicaoController(P1504_MVCBiblio3_PROG21Context context)
        {
            _context = context;
        }

        // função "PopularDropdowns"

        private void PopularDropdowns(int? selectedLivroId = null,
                                  int? selectedLeitorId = null)
        {
            // Cria lista com duas colunas da tabela Livros:
            // Primeira coluna: IDLivro          <- Indice
            // Segunda coluna:  IDLivro - Titulo <- Dados  
            var livros = _context.Livros
                .Select(x => new
                {
                    IDLivro = x.IDLivro,
                    Dados = $"{x.IDLivro} -- {x.Titulo}"
                }).ToList();


            // Cria lista com duas colunas da tabela Leitores:
            // Primeira coluna: IDLeitor                  <- Indice
            // Segunda coluna:  IDLeitor - Nome, Telefone <- Dados 
            var leitores = _context.Leitores
                .Select(x => new
                {
                    IDLeitor = x.IDLeitor,
                    Dados = $"{x.IDLeitor} -- {x.Nome}, {x.Tel}"
                }).ToList();

            // Cria ViewBags como listas de seleção para passar os dados para a View
            ViewBag.LivroInfo = new SelectList(livros, "IDLivro", "Dados", selectedLivroId);
            ViewBag.LeitorInfo = new SelectList(leitores, "IDLeitor", "Dados", selectedLeitorId);

        } // Fim da função "PopularDropdowns()"

        // GET: Requisicao
        public async Task<IActionResult> Index()
        {
            var P1504_MVCBiblio3_PROG21Context = _context.Requisicoes
                              // ACRESCENTAR Entidades Livro e Leitor
                              .Include(e => e.Livro)
                              .Include(e => e.Leitor)
                              // <-- ORDENAR AQUI
                              .OrderBy(e => e.IDRequisicao)
                              .ThenBy(e => e.DataLevantamento);

            return View(await P1504_MVCBiblio3_PROG21Context.ToListAsync());

        } // Fim da função controladora da View Index.cshtml da Requisicao.
        

        // GET: Requisicao/Details/5
        public async Task<IActionResult> Details(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requisicao = await _context.Requisicoes
                .Include(r => r.Leitor)
                .Include(r => r.Livro)
                .FirstOrDefaultAsync(m => m.IDRequisicao == id);
            if (requisicao == null)
            {
                return NotFound();
            }

            return View(requisicao);
        }

        // GET: Requisicao/Create
        public IActionResult Create()
        {
            //ViewData["IDLeitor"] = new SelectList(_context.Leitores, "IDLeitor", "IDLeitor");
            //ViewData["IDLivro"] = new SelectList(_context.Livros, "IDLivro", "IDLivro");
            PopularDropdowns(); 
            
            return View();
        }

        // POST: Requisicao/Create
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create([Bind("IDRequisicao,IDLivro,IDLeitor,DataLevantamento,DataEntrega")] Requisicao requisicao)
        {
            if (ModelState.IsValid)
            {
                _context.Add(requisicao);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            else
            {
                //ViewData["IDLeitor"] = new SelectList(_context.Leitores, "IDLeitor", "IDLeitor", requisicao.IDLeitor);
                //ViewData["IDLivro"] = new SelectList(_context.Livros, "IDLivro", "IDLivro", requisicao.IDLivro);
                PopularDropdowns(requisicao.IDLivro, requisicao.IDLeitor);
                return View(requisicao);
            }
        }
        // GET: Requisicao/Edit/5
        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requisicao = await _context.Requisicoes.FindAsync(id);
            if (requisicao == null)
            {
                return NotFound();
            }
            ViewData["IDLeitor"] = new SelectList(_context.Leitores, "IDLeitor", "IDLeitor", requisicao.IDLeitor);
            ViewData["IDLivro"] = new SelectList(_context.Livros, "IDLivro", "IDLivro", requisicao.IDLivro);
            return View(requisicao);
        }

        // POST: Requisicao/Edit/5
        // To protect from overposting attacks, enable the specific properties you want to bind to.
        // For more details, see http://go.microsoft.com/fwlink/?LinkId=317598.
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, [Bind("IDRequisicao,IDLivro,IDLeitor,DataLevantamento,DataEntrega")] Requisicao requisicao)
        {
             if (id != requisicao.IDRequisicao)
        return NotFound();

    if (!ModelState.IsValid)
    {
        PopularDropdowns(requisicao.IDLivro, requisicao.IDLeitor);
        return View(requisicao);
    }

    try
    {
        _context.Update(requisicao);
        await _context.SaveChangesAsync();
    }
    catch (DbUpdateConcurrencyException)
    {
        if (!_context.Requisicoes.Any(e => e.IDRequisicao == requisicao.IDRequisicao))
            return NotFound();
        else
            throw;
    }

    return RedirectToAction(nameof(Index));
        }

    
        // GET: Requisicao/Delete/5
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var requisicao = await _context.Requisicoes
                .Include(r => r.Leitor)
                .Include(r => r.Livro)
                .FirstOrDefaultAsync(m => m.IDRequisicao == id);
            if (requisicao == null)
            {
                return NotFound();
            }

            return View(requisicao);
        }

        // POST: Requisicao/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var requisicao = await _context.Requisicoes.FindAsync(id);
            if (requisicao != null)
            {
                _context.Requisicoes.Remove(requisicao);
            }

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));
        }

        private bool RequisicaoExists(int id)
        {
            return _context.Requisicoes.Any(e => e.IDRequisicao == id);
        }

        //********************************************
        //* Função "RequisicoesPorData()"
        //* Verbo GET
        //* - Apresentação da View
        //********************************************
        [HttpGet]
        public IActionResult RequisicoesPorData()
        {
            var vm = new RequisicoesPorDataViewModel
            {
                Filtro = new RequisicaoFiltroViewModel(),
                LivrosL = new List<LivroListagemVM>(),
                LeitoresL = new List<LeitorListagemVM>(),
                RequisicoesL = new List<RequisicaoListagemVM>()
            };

            return View(vm);
        } // Fim da função.

        //********************************************
        //* Função "RequisicoesPorData()"
        //* Verbo POST
        //* - Processamento das Entradas
        //* - Apresentação da Listagem
        //********************************************
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> RequisicoesPorData(
            RequisicoesPorDataViewModel vm)
        {
            // 00. Se o modelo não for válido:
            //     Volta a apresentar a View
            if (!ModelState.IsValid)
                return View(vm);

            // 01. Criação da consulta de base.
            var query = _context.Requisicoes.AsQueryable();

            // 02. Aplica filtros de data
            if (vm.Filtro.DataInicio.HasValue)
                query = query.Where(r => r.DataLevantamento
                >= vm.Filtro.DataInicio.Value);

            if (vm.Filtro.DataFim.HasValue)
                query = query.Where(r => r.DataLevantamento
                <= vm.Filtro.DataFim.Value);

            // 03. De acordo com o tipo de consulta, 
            //     SEleciona os campos apropriados.
            switch (vm.Filtro.TipoConsulta?.ToLower())
            {
                case "livros":
                    vm.LivrosL = await query
                        .GroupBy(r => new {
                            r.Livro.IDLivro,
                            r.Livro.Titulo,
                            r.Livro.Autor
                        })
                        .Select(g => new LivroListagemVM
                        {
                            Id = g.Key.IDLivro,
                            Titulo = g.Key.Titulo,
                            Autor = g.Key.Autor,
                            NumLevantamentos = g.Count()
                        })
                        .ToListAsync();
                    break;

                case "leitores":
                    vm.LeitoresL = await query
                        .GroupBy(r => new {
                            r.Leitor.IDLeitor,
                            r.Leitor.Nome,
                            r.Leitor.Email
                        })
                        .Select(g => new LeitorListagemVM
                        {
                            Id = g.Key.IDLeitor,
                            Nome = g.Key.Nome,
                            Email = g.Key.Email,
                            NumLevantamentos = g.Count()
                        })
                        .ToListAsync();
                    break;

                default:
                    vm.RequisicoesL = await query
                        .Select(r => new RequisicaoListagemVM
                        {
                            Id = r.IDRequisicao,
                            LivroTitulo = r.Livro.Titulo,
                            LeitorNome = r.Leitor.Nome,
                            DataRequisicao = r.DataLevantamento
                        })
                        .ToListAsync();
                    break;
            } // Fim do switch.

            return View(vm);
        }  // Fim da função.



    }// Fim da classe RequisicaoController.
}// Fim do namespace P1504_MVCBiblio3_PROG21.Controllers.
