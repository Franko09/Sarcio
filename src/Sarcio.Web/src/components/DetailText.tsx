import Typography from '@mui/material/Typography';

interface DetailTextProps {
  heading: string;
  /** The text, line breaks kept; when null, `emptyText` shows instead, muted. */
  text: string | null;
  emptyText: string;
}

/** A headed block of free text in a details drawer, such as a description or notes. */
export default function DetailText({ heading, text, emptyText }: DetailTextProps) {
  return (
    <section>
      <Typography variant="subtitle2" component="h3" gutterBottom>
        {heading}
      </Typography>
      <Typography
        variant="body2"
        sx={{
          whiteSpace: 'pre-line',
          overflowWrap: 'anywhere',
          ...(!text && { color: 'text.secondary', fontStyle: 'italic' }),
        }}
      >
        {text || emptyText}
      </Typography>
    </section>
  );
}
