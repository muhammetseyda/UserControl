using FluentValidation;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace UserControl.Application.Features.User.Commands.UpdateUser
{
    public class UpdateUserCommandValidator : AbstractValidator<UpdateUserCommand>
    {
        public UpdateUserCommandValidator()
        {
            RuleFor(x => x.Id).NotEmpty().WithMessage("Id alanı boş geçilemez.");
            RuleFor(x => x.Ad).NotEmpty().WithMessage("Ad alanı boş geçilemez.");
            RuleFor(x => x.Soyad).NotEmpty().WithMessage("Soyad alanı boş geçilemez.");
            RuleFor(x => x.Mail).NotEmpty().WithMessage("Mail alanı boş geçilemez.")
                                .EmailAddress().WithMessage("Geçerli bir mail adresi giriniz.");
            RuleFor(x => x.Adresi).MaximumLength(200).WithMessage("Adres alanı en fazla 200 karakter olabilir.");
        }
    }
}
