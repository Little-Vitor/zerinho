namespace ExpenseService.Application.Exceptions;

public class ExpenseNotFoundException : Exception
{
    public ExpenseNotFoundException() : base("Despesa não encontrada.") { }
}

public class CategoryNotFoundException : Exception
{
    public CategoryNotFoundException() : base("Categoria não encontrada.") { }
}

public class NotTripParticipantException : Exception
{
    public NotTripParticipantException() : base("Você não participa desta viagem.") { }
}

public class NotExpenseOwnerException : Exception
{
    public NotExpenseOwnerException() : base("Somente quem criou a despesa pode editá-la.") { }
}

public class InvalidExpenseParticipantsException : Exception
{
    public InvalidExpenseParticipantsException(string message) : base(message) { }
}

public class TripServiceUnavailableException : Exception
{
    public TripServiceUnavailableException() : base("Não foi possível validar a viagem no momento. Tente novamente.") { }
}

public class SettlementPaymentNotFoundException : Exception
{
    public SettlementPaymentNotFoundException() : base("Registro de pagamento não encontrado.") { }
}

public class NotSettlementReceiverException : Exception
{
    public NotSettlementReceiverException() : base("Somente quem recebeu o pagamento pode confirmá-lo.") { }
}
