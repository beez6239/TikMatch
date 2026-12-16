export function DisplayErrors(errors: string[]) {

var errorspans = document.querySelectorAll('.errorspan') as NodeListOf<HTMLSpanElement>;

 if(errorspans)
 {
    errorspans.forEach((s,i)=> {
         s.style.visibility = 'hidden';
         if(!s.classList.contains('hidden'))
             s.classList.add('hidden');
    });
 }
  if (errors) {
    errors.forEach((error ,index) => {

        const span = document.getElementById(error) as HTMLSpanElement;
        if(span)
        {
           if(span.classList.contains('hidden'))
               span.classList.remove('hidden');
            span.style.visibility = 'visible'
        }
    });
  }
}
