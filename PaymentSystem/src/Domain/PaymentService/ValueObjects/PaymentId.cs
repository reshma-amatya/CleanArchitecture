using Domain.SharedKernel;
using System;
using System.Collections.Generic;

namespace Domain.PaymentService.ValueObjects
{
    /*public record PaymentId(Guid Value)
    {
        public static PaymentId New() => new(Guid.NewGuid());
        public static implicit operator Guid(PaymentId id) => id.Value;
        public static implicit operator PaymentId(Guid value) => new(value);
    }*/

    public class PaymentId : ValueObject
    {
        public Guid Value { get; }
    
        public PaymentId(Guid value)
        {
            if (value == Guid.Empty)
            {
                throw new ArgumentException("Payment ID cannot be empty", nameof(value));
            }

            Value = value;
        }

        // Keep only one implicit conversion to Guid
        public static implicit operator Guid(PaymentId id) => id?.Value ?? Guid.Empty;

        // Keep only one explicit conversion from Guid
        public static explicit operator PaymentId(Guid value) => new PaymentId(value);


        // Optionally, add static factory method
        public static PaymentId New() => new PaymentId(Guid.NewGuid());
    
        // Override equality members
        public bool Equals(PaymentId other)
        {
            if (other is null) return false;
            return Value.Equals(other.Value);
        }
 
        public override bool Equals(object? obj) => 
            obj is PaymentId other && Equals(other);
    
        public override int GetHashCode() => Value.GetHashCode();
    
        public static bool operator ==(PaymentId left, PaymentId right) => 
            left is not null && right is not null && left.Equals(right);
    
        public static bool operator !=(PaymentId left, PaymentId right) => 
            !(left == right);

        public override string ToString() => Value.ToString();
        
        protected override IEnumerable<object> GetEqualityComponents()
        {
            yield return Value;
        }
        
    }

}
