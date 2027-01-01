# Makes the app's hooks/more.js: twin.js, and after it Emotes.cs and Friends.cs in JavaScript.
# perl twin.pl <folder of the .cs files> <more.js>
use strict; my ($d, $to) = @ARGV; local $/;
sub get { open my $f, '<:encoding(UTF-8)', "$d/$_[0]" or die "$_[0]: $!"; my $t = <$f>; $t =~ s/\r//g; $t =~ s/^\x{FEFF}//; $t }
my $type = qr/(?:double|int|bool|string|Friend)(?:\[\])?/;
my $out = get('twin.js');
my (@rooms, @longs, @names);
my $stage = get('Stage.cs');
while ($stage =~ /\{ "(\w+)", new Show\((\d+), \(p, ms\) => p\.(\w+)\(ms\)\) \},?\s*\/\/ (\d+) (\d+) (\d+)/g) { push @longs, "$1: $2"; push @names, "$1: $3"; push @rooms, "$1: [$4, $5, $6]"; }
for my $file ('Emotes.cs', 'Friends.cs') {
    my $t = get($file);
    $t =~ s/^.*?partial class Pet\n\{\n//s or die; $t =~ s/\}\s*$//;
    $t =~ s/^    //mg;
    $t =~ s{///}{//}g;
    1 while $t =~ s/new(?: $type)?\[\] \{([^{}]*)\}/[$1]/g;
    $t =~ s/^(?:static )?(?:void|$type) (\w+)\(([^)]*)\)/my ($n, $a) = ($1, $2); $a =~ s{$type }{}g; "function $n($a)"/gme;
    $t =~ s/\b(?:const )?$type (?=\w+\s*(?:=|,|;))/let /g;
    $t =~ s/ == / === /g; $t =~ s/ != / !== /g; $t =~ s/\.Length\b/.length/g;
    $t =~ s/Sprite\.Body/BODY/g; $t =~ s/Sprite\.Near/NEAR/g; $t =~ s/Sprite\.Shade/SHADE/g; $t =~ s/Sprite\.Eye/EYE/g;
    $t =~ s/Pick\(Confetti\)/Pick(CONFETTI)/g; $t =~ s/Wear\.Is\(/Wears(/g; $t =~ s/world\.Birthday/S.props.isBirthday/g; $t =~ s/\bAsleep\b/S.asleep/g;
    $t =~ s{\bConfetti\[}{CONFETTI[}g; $t =~ s{\bbeatMark\b}{S.act.beat}g;
    $t =~ s/pose\.(Left|Right)\.Up/"pose." . lc($1) . ".up"/ge; $t =~ s/pose\.Kick/pose.kick/g;
    $t =~ s/\n\{/ {/g; $t =~ s/\)\n\s*\{/) {/g; $t =~ s/else\n\s*\{/else {/g;
    $t =~ s/;$//mg; $t =~ s/\b(\d+)\.0\b/$1/g;
    die "$file: $&" if $t =~ /\b(?:double|string|bool|Math\.\w+|new) .*/;
    $out .= "\n$t";
}
$out .= "\nconst MORE = { " . join(', ', @names) . " }\n\n/** How long each runs, in ms. */\nexport const LENGTHS = { " . join(', ', @longs) . " }\n\n/** The room each needs: to his open side, to the other, and upwards. */\nexport const ROOMS = { " . join(', ', @rooms) . " }\n";
open my $o, '>:encoding(UTF-8)', $to or die; binmode $o, ':raw:encoding(UTF-8)'; print $o $out; print scalar(@names), " emotes, ", length($out), " letters\n";
