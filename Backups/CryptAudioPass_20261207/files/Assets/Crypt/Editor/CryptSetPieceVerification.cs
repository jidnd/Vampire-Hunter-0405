using System.Collections;
using System.IO;
using System.Linq;
using UnityEngine;
using UnityEngine.AI;
using VampireHunter.Crypt;

public sealed partial class CryptCinematicVerificationDriver
{
    IEnumerator SetPieceChecks()
    {
        var beats = chapter.setPieces;
        Check(beats && beats.villagers.Length == 2 && beats.passageTorches.Length == 4, "scene binds two memory figures and four route torches");
        Fresh(0, "human-memory");
        chapter.Warp(new Vector3(-1, 0, 16));
        yield return null;
        Check(!beats.MemoryPlaying && beats.villagers.All(figure => figure.GetComponentsInChildren<Renderer>().All(renderer => !renderer.enabled)), "Humans cannot see the return memory");

        chapter.progress.Infect();
        chapter.ApplyWorld();
        yield return new WaitForSeconds(.9f);
        Check(beats.MemoryPlaying && beats.villagers.All(figure => figure.GetComponentsInChildren<Renderer>().Any(renderer => renderer.enabled)),
            "infected player returning on foot reveals both villager silhouettes");
        Check(Time.timeScale == 1 && !DemoGameplayGate.InputBlocked && !chapter.ModalOpen && !chapter.progress.echoAttuned,
            "the optional memory leaves the player in control and the gate locked");
        Check(beats.villagers.All(figure => !figure.GetComponentInChildren<Collider>() && !figure.GetComponentInChildren<NavMeshAgent>()),
            "the memory figures have no physical or navigation obstruction");
        Shot(Path.Combine(root,"04-return-memory.png"));
        yield return new WaitForSeconds(2.8f);
        Check(!beats.MemoryPlaying && beats.villagers.All(figure => figure.GetComponentsInChildren<Renderer>().All(renderer => !renderer.enabled)),
            "the memory fades and does not immediately repeat while standing on its route");

        chapter.Warp(new Vector3(-2.4f, 0, 8.6f));
        yield return null;
        chapter.Interact("echo");
        Check(chapter.progress.echoAttuned && beats.PassageOpening && chapter.echoGate.activeSelf &&
            chapter.progress.bp == 20 && chapter.progress.committedC == 25, "attunement commits once, keeps iron closed during the reveal and spends nothing");
        Check(chapter.ObjectiveText.Contains("opening north gate"), "the objective identifies the opening gate while its route torches light");
        yield return new WaitForSeconds(.45f);
        Check(beats.passageTorches.Count(torch => torch.activeSelf) == 1 && !DemoGameplayGate.InputBlocked, "the nearest torch lights first with movement available");
        chapter.TogglePreparation();
        yield return new WaitForSecondsRealtime(.35f);
        Check(beats.PassageOpening && beats.passageTorches.Count(torch => torch.activeSelf) == 1, "preparation pauses the traveling light and iron gate");
        chapter.TogglePreparation();
        chapter.Warp(new Vector3(0, 0, 23.3f));
        yield return new WaitForSeconds(1.23f);
        Check(beats.gateBars[4].localPosition.y > beats.gateBars[0].localPosition.y && chapter.echoGate.activeSelf, "center bars rise ahead of outer bars while the passage remains solid");
        Shot(Path.Combine(root,"04-northern-gate.png"));
        yield return new WaitForSeconds(1.25f);
        var route = new NavMeshPath();
        Check(!beats.PassageOpening && !chapter.echoGate.activeSelf && beats.passageTorches.All(torch => torch.activeSelf) &&
            chapter.GetComponent<NavMeshAgent>().CalculatePath(chapter.preparationSpawn.position, route) &&
            route.status == NavMeshPathStatus.PathComplete, "fully raised iron gate opens a complete path to 05");

        Fresh(1, "load-during-gate");
        chapter.progress.echoAttuned = false;
        chapter.ApplyWorld();
        chapter.Interact("echo");
        Check(beats.PassageOpening && chapter.Load() && chapter.progress.echoAttuned, "loading during the gate reveal retains the committed attunement");
        chapter.ApplyWorld();
        Check(!beats.PassageOpening && !chapter.echoGate.activeSelf && beats.passageTorches.All(torch => torch.activeSelf), "loading the committed state settles the gate open");

        Fresh(1, "shield-charge");
        Check(sequence.PlayGuardian(), "guardian introduction starts on a fresh save");
        yield return new WaitForSecondsRealtime(1.2f);
        var current = beats.transform.Find("Ritual current").GetComponent<LineRenderer>();
        Check(current.enabled && current.GetPosition(35).z < current.GetPosition(0).z && !chapter.progress.InCombat, "guardian intro sends the current from the conduit toward the shield");
        Shot(Path.Combine(root,"05-guardian-current.png"));
        presentation.Skip();
        yield return null; yield return null; yield return null;
        Check(!current.enabled && !chapter.ritual.Warning, "skipping the introduction clears its current without starting a ritual pulse");

        Fresh(1, "one-burst-two-results");
        Check(chapter.BeginBattle(), "05 encounter starts from the authorized preparation position");
        chapter.elite.enabled = false;
        chapter.Warp(new Vector3(1, 0, 46.9f));
        Vector3 aim = new Vector3(0, 0, 46.9f);
        Check(chapter.ritual.BeginWarning(chapter.transform.position) && chapter.TryBurst(aim), "one in-range burst aims between the guardian and a charging conduit");
        yield return new WaitForSeconds(.88f);
        Check(chapter.progress.bp == 0 && chapter.progress.pendingC == 5 && chapter.elite.HealthFraction == .75f &&
            !chapter.elite.Shielded && chapter.ritual.InterruptedPulses == 1 && chapter.ritual.SourceSuppressed,
            "one paid release breaks the shield and stops the warning with its normal damage and corruption");
        Check(beats.DoubleBreakActive && chapter.InterruptNotice.Contains("SHIELD SHATTERED") &&
            current.enabled && current.GetPosition(35).z > current.GetPosition(0).z,
            "the combined action visibly sends blood back to the conduit and labels both results");
        Shot(Path.Combine(root,"05-burst-backflow.png"));
        yield return new WaitForSeconds(1.05f);
        Check(!beats.DoubleBreakActive && !current.enabled && chapter.ritual.SourceSuppressed, "backflow fades while the existing ritual interrupt remains active");

        Fresh(1, "ordinary-shield-break");
        chapter.BeginBattle();
        chapter.elite.enabled = false;
        chapter.Warp(new Vector3(1, 0, 46.9f));
        Check(chapter.TryBurst(aim), "ordinary burst remains available without a ritual warning");
        yield return new WaitForSeconds(.65f);
        Check(!chapter.elite.Shielded && !beats.DoubleBreakActive && chapter.ritual.InterruptedPulses == 0,
            "shield-only release never shows the simultaneous break effect");
        chapter.elite.enabled = true;
        chapter.SetPreset(0);
    }
}
