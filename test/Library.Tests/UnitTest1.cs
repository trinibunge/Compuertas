using NUnit.Framework;
using Library;

namespace Library.Tests
{
    public class CompuertaTests
    {
        [Test]
        public void CompuertaAND_TodosVerdaderos_DevuelveTrue()
        {
            var and = new CompuertaAND();
            and.AddInput(true);
            and.AddInput(true);
            Assert.IsTrue(and.Evaluar());
        }

        [Test]
        public void CompuertaAND_AlgunoFalso_DevuelveFalse()
        {
            var and = new CompuertaAND();
            and.AddInput(true);
            and.AddInput(false);
            Assert.IsFalse(and.Evaluar());
        }

        [Test]
        public void CompuertaOR_AlgunoVerdadero_DevuelveTrue()
        {
            var or = new CompuertaOR();
            or.AddInput(false);
            or.AddInput(true);
            Assert.IsTrue(or.Evaluar());
        }

        [Test]
        public void CompuertaOR_TodosFalsos_DevuelveFalse()
        {
            var or = new CompuertaOR();
            or.AddInput(false);
            or.AddInput(false);
            Assert.IsFalse(or.Evaluar());
        }

        [Test]
        public void CompuertaNOT_True_DevuelveFalse()
        {
            var not = new CompuertaNOT();
            not.AddInput(true);
            Assert.IsFalse(not.Evaluar());
        }

        [Test]
        public void CompuertaNOT_False_DevuelveTrue()
        {
            var not = new CompuertaNOT();
            not.AddInput(false);
            Assert.IsTrue(not.Evaluar());
        }

        [Test]
        public void CompuertaNOT_MasDeUnInput_LanzaExcepcion()
        {
            var not = new CompuertaNOT();
            not.AddInput(true);
            Assert.Throws<InvalidOperationException>(() => not.AddInput(false));
        }
    }
}