using Microsoft.AspNetCore.Mvc;
using SistemaFinanceiro.Data;
using SistemaFinanceiro.Models;
using System.Data;


namespace SistemaFinanceiro.Controllers
{
    public class FinanceiroController(AppDbContext context) : Controller
    {

        private readonly AppDbContext _context = context;

        public ActionResult Index()
        {
            
            var lancamentos = _context.Lancamentos
                              .OrderBy(l => l.Data) // ordem crescente por data
                              .ToList();


            ViewBag.TotalReceitas = lancamentos.Where(l => l.Tipo == "Receita").Sum(l => l.Valor);

            ViewBag.TotalDespesas = lancamentos.Where(l => l.Tipo == "Despesa").Sum(l => l.Valor);

            ViewBag.Saldo = ViewBag.TotalReceitas - ViewBag.TotalDespesas;

            ViewBag.TotalAplicacao = lancamentos.Where(l => l.Tipo == "Aplicacao").Sum(l => l.Valor);

            return View(lancamentos);
        }

        public IActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Create(Lancamento lancamento)
        {
            if (ModelState.IsValid)
            {
                _context.Lancamentos.Add(lancamento);
                _context.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(lancamento);
        }

        public IActionResult Delete(int id)
        {
            var lancamento = _context.Lancamentos.FirstOrDefault(x => x.ID == id);
            if (lancamento == null)
            {
                return NotFound();
            }
            return View(lancamento);
        }
        [HttpPost]

        public IActionResult DeleteConfirmed(int id)
        {
            var lancamento = _context.Lancamentos.FirstOrDefault(x => x.ID == id);
            if (lancamento == null)
            {
                return NotFound();
            }
            _context.Lancamentos.Remove(lancamento);
            _context.SaveChanges();
            return RedirectToAction("Index");
        }
        public IActionResult Update(int id)
        {
            var lancamento = _context.Lancamentos.FirstOrDefault(x => x.ID == id);
            if (lancamento == null)
            {
                return NotFound();
            }
            return View(lancamento);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult UpdateConfirmed(Lancamento model)
        {
            if (!ModelState.IsValid)
            {
                return View("Update", model);
            }

            var lancamento = _context.Lancamentos.FirstOrDefault(x => x.ID == model.ID);
            if (lancamento == null)
            {
                return NotFound();
            }

            // Atualize os campos que podem ser editados
            lancamento.Descricao = model.Descricao;
            lancamento.Valor = model.Valor;
            lancamento.Tipo = model.Tipo;
            lancamento.Categoria = model.Categoria;
            lancamento.Data = model.Data;

            _context.SaveChanges();
            return RedirectToAction("Index");
        }

        public IActionResult FiltrarPorData()
        {
            return View();
        }
        // Filtrar por Data
        [HttpPost]

        public IActionResult FiltrarPorData(DateTime? dataInicial, DateTime? dataFinal)
        {
            var query = _context.Lancamentos.AsQueryable();
            if (dataInicial.HasValue && dataFinal.HasValue)
            {
                var dataFinalAjustada = dataFinal.Value.AddDays(1).AddSeconds(-1);

                query = query.Where(l => l.Data >= dataInicial.Value && l.Data <= dataFinalAjustada);
            }

            var lancamentos = query.ToList();

            var modelo = new FiltroFinanceiro
            {
                DataInicial = dataInicial,
                DataFinal = dataFinal,
                Lancamentos = lancamentos,
                TotalReceitas = lancamentos.Where(l => l.Tipo == "Receita").Sum(l => l.Valor),
                TotalDespesas = lancamentos.Where(l => l.Tipo == "Despesa").Sum(l => l.Valor),
                Saldo = lancamentos.Where(l => l.Tipo == "Receita").Sum(l => l.Valor) - lancamentos.Where(l => l.Tipo == "Despesa").Sum(l => l.Valor),
                TotalAplicacao = lancamentos.Where(l => l.Tipo == "Aplicacao").Sum(l => l.Valor)
            };

            modelo.Saldo = modelo.TotalReceitas - modelo.TotalDespesas;

            return PartialView("_GridFiltrada", modelo);

        }







    }
}
