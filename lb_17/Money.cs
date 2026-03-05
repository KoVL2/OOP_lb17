using lb_17;
using System;

namespace lb_17
{
    class Money : Pair
    {
        private long hryvnia;
        private byte kopiyka;

        public Money(long hryvnia = 0, byte kopiyka = 0)
        {
            this.hryvnia = hryvnia;
            this.kopiyka = kopiyka;
            Normalize();
        }

        // Нормалізація – переведення копійок у гривні при переповненні
        private void Normalize()
        {
            if (kopiyka >= 100)
            {
                hryvnia += kopiyka / 100;
                kopiyka = (byte)(kopiyka % 100);
            }
            else if (kopiyka < 0) // для випадків віднімання
            {
                long borrow = (-kopiyka + 99) / 100;
                hryvnia -= borrow;
                kopiyka = (byte)((kopiyka + borrow * 100) % 100);
            }
        }

        public override Pair Add(Pair other)
        {
            if (other is Money m)
            {
                long newHryvnia = this.hryvnia + m.hryvnia;
                byte newKopiyka = (byte)(this.kopiyka + m.kopiyka);
                return new Money(newHryvnia, newKopiyka);
            }
            throw new ArgumentException("Несумісні типи");
        }

        public override Pair Subtract(Pair other)
        {
            if (other is Money m)
            {
                long newHryvnia = this.hryvnia - m.hryvnia;
                int newKopiyka = this.kopiyka - m.kopiyka;
                // Тимчасово використовуємо long, потім нормалізуємо
                Money result = new Money(newHryvnia, 0);
                result.kopiyka = (byte)((newKopiyka + 100) % 100);
                result.hryvnia -= (newKopiyka < 0) ? 1 : 0;
                return result;
            }
            throw new ArgumentException("Несумісні типи");
        }

        public override Pair Multiply(Pair other)
        {
            
            if (other is Money m)
            {
                throw new NotSupportedException("Множення Money на Money не підтримується");
            }
            else if (other is Fraction f)
            {
                throw new NotImplementedException();
            }
            else
            {
                throw new ArgumentException("Тип не підтримується");
            }
        }

        public override Pair Divide(Pair other)
        {
            throw new NotSupportedException("Ділення Money на Money не підтримується");
        }

        public override string ToString()
        {
            return $"{hryvnia} грн {kopiyka:D2} коп";
        }

        public static Money Parse(string s)
        {
            var parts = s.Split(new[] { ' ', 'г', 'р', 'н', 'к', 'о', 'п' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 2 && long.TryParse(parts[0], out long h) && byte.TryParse(parts[1], out byte k))
                return new Money(h, k);
            throw new FormatException("Неправильний формат грошей");
        }
    }
}