import { useId } from 'react';
import type { ReactNode } from 'react';
import FormControl from '@mui/material/FormControl';
import FormHelperText from '@mui/material/FormHelperText';
import FormLabel from '@mui/material/FormLabel';

/** Props to spread on the field's input so the label and help text point at it. */
export interface FieldInputProps {
  id: string;
  'aria-describedby'?: string;
}

interface FormFieldProps {
  label: string;
  required?: boolean;
  /** Shown in red under the input, replacing the help text. */
  error?: string;
  /** Shown under the input when there is no error, e.g. a character count. */
  helperText?: ReactNode;
  /** Renders the input; spread the given props on it. */
  children: (input: FieldInputProps) => ReactNode;
}

/** A labelled form input with its error or help text below, in the theme's label-above style. */
export default function FormField({ label, required = false, error, helperText, children }: FormFieldProps) {
  const id = useId();
  const helperId = `${id}-helper`;
  const help = error ?? helperText;

  return (
    <FormControl fullWidth required={required} error={error !== undefined}>
      <FormLabel htmlFor={id}>{label}</FormLabel>
      {children({ id, 'aria-describedby': help ? helperId : undefined })}
      {help && <FormHelperText id={helperId}>{help}</FormHelperText>}
    </FormControl>
  );
}
