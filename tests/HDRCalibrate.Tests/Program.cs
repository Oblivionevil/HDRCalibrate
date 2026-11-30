using HDRCalibrate.Core;
using HDRCalibrate.Dwm;
using HDRCalibrate.Services;
using HDRCalibrate.ViewModels;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Threading;

namespace HDRCalibrate.Tests
{
    internal static class Program
    {
        private static readonly List<string> Passed = new List<string>();

        private static int Main()
        {
            try
            {
                Run("Gamma preset commands", TestGammaPresetCommands);
                Run("Active display detection", TestDisplayDetection);
                Run("SDR-only adjustment math", TestSdrAdjustmentMath);
                Run("Pinned dwmcore builds bind version, hash and plan", TestPinnedDwmCoreBuilds);
                Run("Installed dwmcore six-export manifest", TestDwmCoreCompatibility);
                Run("DWM compatibility follows the SDR shader manifest, not the file hash", TestDwmCoreAlteredFileRejected);
                Run("Updates that change only other library functions stay compatible", TestComponentStoreDwmCoreCopies);
                Run("A recompiled SDR export is recognized by its anchored sRGB constants", TestRecompiledExportRecognized);
                Run("A recompiled SDR export without the sRGB constant roles is rejected", TestRecompiledExportWithoutAnchorsRejected);
                Run("DWM ABI-preserving constant patch dry-run", TestDwmShaderRewrite);
                Run("All non-target DWM shader bytes remain unchanged", TestDwmNonTargetShadersUnchanged);
                Run("DWM constant patch boundary matrix", TestDwmShaderRewriteBoundaryMatrix);
                Run("Unexpected DWM shader bytes are rejected", TestDwmShaderAbiMismatchRejected);
                Run("Unsafe full-shader controls are rejected", TestUnsupportedDwmSettings);
                Run("DWM read-only preflight", TestDwmPreflight);
                Run("DWM patch-plan fingerprint is deterministic and settings-bound", TestDwmPatchPlanFingerprint);
                Run("DWM file and mapped-image patch plans agree", TestMappedDwmPatchPlanFingerprint);
                Run("Timed DWM protocol validation", TestTimedDwmTestSequence);
                Run("Timed DWM recovery result validation", TestTimedDwmTestTimingCompensation);
                Run("Supervised apply accepts only an exact committed handshake", TestSupervisedApplyProtocol);
                Run("Supervised apply rejects tampered or incomplete evidence", TestSupervisedApplyProtocolRejections);
                Run("DWM command contract defaults to Unknown", TestTimedDwmTestFailureReset);
                Run("DWM state persistence", TestDwmStatePersistence);
                Run("DWM restart cooldown exact boundary and unchanged rejection marker", DwmRestartCooldownTests.BoundaryAndNoWriteOnReject);
                Run("DWM restart cooldown malformed and future markers stay guarded", DwmRestartCooldownTests.InvalidAndFutureMarkers);
                Run("DWM restart cooldown queries are read-only and shared", DwmRestartCooldownTests.IndependentStateAndReadOnlyQuery);
                Run("DWM restart cooldown read and clock errors fail closed", DwmRestartCooldownTests.GuardErrorsFailClosed);
                Run("A declined helper start releases only its own restart marker", DwmRestartCooldownTests.UnusedMarkIsReleasedOnlyForItsOwnAttempt);
                Run("DWM cooldown retains the test until Apply becomes available", TestApplyCooldownCountdown);
                Run("A pre-helper cooldown rejection cannot revoke the test", TestApplyCooldownFailureKeepsProof);
                Run("Unreadable cooldown cannot enable Apply", TestApplyCooldownReadFailure);
                Run("A declined UAC prompt keeps the successful test", TestApplyElevationCancelKeepsProof);
                Run("A declined UAC prompt for a new test keeps the startup approval", TestTimedTestElevationCancelKeepsApproval);
                Run("A declined UAC prompt keeps the program gamma approval", TestElevationCancelKeepsProgramApproval);
                Run("Startup activation waits out the restart guard and never revokes for it", TestStartupActivationRestartGuard);
                Run("The restart guard holds while an abandoned helper runs", ReviewRegressionTests.AbandonedHelperHoldsRestartGuard);
                Run("A DWM state without start time is never current", ReviewRegressionTests.StateWithoutStartTimeIsNotCurrent);
                Run("DWM state loading rejects DTDs and Clear removes the backup", ReviewRegressionTests.DwmStateStoreIsHardened);
                Run("A long-revoked startup approval stays silent at logon", TestRevokedStartupStaysSilentAtLogon);
                Run("The restart guard counts from the end of a started helper", DwmRestartCooldownTests.HelperEndRestartsTheGuard);
                Run("The elevated helper accepts only the app request directory", ReviewRegressionTests.IpcRootAcceptsOnlyTheAppRequestDirectory);
                Run("Legacy MHC2 cleanup failures never block DWM operations", ReviewRegressionTests.LegacyProfileCleanupNeverBlocks);
                Run("Setup never writes through a junction below its root", ReviewRegressionTests.SetupNeverWritesThroughNestedJunctions);
                Run("An unrecorded helper end keeps the restart guard", ReviewRegressionTests.UnrecordedHelperEndHoldsRestartGuard);
                Run("Legacy profile cleanup keeps a profile chosen later", ReviewRegressionTests.LegacyProfileResetKeepsLaterUserChoice);
                Run("A legacy restore point survives a new adapter LUID", ReviewRegressionTests.LegacyRestorePointSurvivesANewAdapterLuid);
                Run("Uninstall keeps its uninstaller while the record is locked", SetupTests.UninstallKeepsItsUninstallerWhileTheRecordIsLocked);
                Run("The emergency reset shows the restart guard at once", TestResetShowsRestartGuard);
                Run("Setup keeps the only copy of an incomplete rollback", ReviewRegressionTests.SetupKeepsBackupsOfAnIncompleteRollback);
                Run("Program gamma states that no Windows build is released for it", ReviewRegressionTests.ProgramGammaReportsThatNoBuildIsReleased);
                Run("Startup activation approval is exact and fail-closed", TestStartupActivationPolicy);
                Run("Startup activation policy persistence is atomic", TestStartupActivationPolicyPersistence);
                Run("Startup activation disable failures remain visible", TestStartupActivationDisableFailure);
                Run("Windows environment approval compares every update identity", TestWindowsEnvironmentIdentity);
                Run("Windows environment guard fails closed before side effects", TestWindowsEnvironmentGuard);
                Run("Supervised apply refuses missing Windows test evidence before starting", TestSupervisedApplyRequiresWindowsEnvironment);
                Run("DWM IPC round-trips the exact expected Windows environment", TestWindowsEnvironmentRequestRoundTrip);
                Run("Startup approval file revocation blocks an in-flight activation", TestStartupApprovalFileProof);
                Run("Startup proof capture requires the original enabled approval", TestStartupProofCaptureRequiresEnabledPolicy);
                Run("Startup activation rejects every Windows update component", TestStartupWindowsUpdateMatrix);
                Run("Startup activation rejects legacy and incomplete Windows identities", TestStartupInvalidWindowsIdentity);
                Run("Windows identity capture failures remain fail-closed", TestStartupWindowsIdentityCaptureFailure);
                Run("Timed test approval is bound to the unchanged Windows environment", TestTimedTestWindowsEnvironmentBinding);
                Run("Windows update revocation survives restart and build rollback", TestStartupWindowsUpdateRevocationPersistence);
                Run("Disabled startup approvals are revoked after Windows updates", TestDisabledStartupWindowsUpdateRevocation);
                Run("Windows update revocation failures retain a safe startup fallback", TestStartupWindowsUpdateRevocationFailures);
                Run("A new Windows environment needs a new test and explicit startup enable", TestStartupWindowsUpdateReapproval);
                Run("WPF view model preflight initialization", TestViewModelInitialization);
                Run("Stale legacy profile rollback is idempotent", TestStaleLegacyProfileRollback);
                Run("Autostart command is exact and quoted", TestAutostartCommand);
                Run("Autostart store toggles per-user Run value", TestAutostartToggle);
                Run("Autostart UI reports registry failures", TestAutostartUiFailure);
                Run("Tray and installer arguments are parsed exactly", TestStartupArguments);
                Run("Single-instance activation and exit signals", TestSingleInstanceSignals);
                Run("Exit requests wait for critical operations", TestExitRequestGate);
                Run("Program profiles use exact arguments and safe local paths", ProgramProfileTests.ArgumentsAndPaths);
                Run("Program profiles recognize only supported browser products", ProgramProfileTests.BrowserRecognition);
                Run("Program profile persistence is atomic and rejects duplicates", ProgramProfileTests.Persistence);
                Run("Corrupt or future program profile stores fail closed", ProgramProfileTests.CorruptStore);
                Run("Program launch plans preserve the executable and fixed arguments", ProgramProfileTests.LaunchPlans);
                Run("Running and unsupported program launches are refused in both privilege modes", ProgramProfileTests.LaunchGuards);
                Run("Elevated program launches delegate exact arguments to Explorer", ProgramProfileTests.ElevatedLaunchRouting);
                Run("Explorer launch failures never retry through a second mechanism", ProgramProfileTests.ExplorerFailureDoesNotRetry);
                Run("Program gamma requires exact committed apply evidence", ProgramGammaApprovalTests.CommittedEvidence);
                Run("Global shader support cannot authorize private DWM hooks", ProgramGammaApprovalTests.SeparatePrivateBuildGate);
                Run("Unsupported private hooks preserve a successful global gamma commit", ProgramGammaApprovalTests.UnsupportedPrivateBuildPreservesGlobalCommit);
                Run("Program gamma approval binds process and settings", ProgramGammaApprovalTests.IdentityAndSettingsChanges);
                Run("Program gamma snapshots revoke permanently", ProgramGammaApprovalTests.SnapshotsAndLiveness);
                Run("Program gamma approval binds Windows identity", ProgramGammaApprovalTests.WindowsIdentityChanges);
                Run("Program gamma requires manual approval and test", ProgramGammaControllerTests.ApprovalAndManualActivationGates);
                Run("Unsupported private build cannot find targets or launch a helper", ProgramGammaControllerTests.UnsupportedBuildNeverFindsTargetOrLaunchesHelper);
                Run("Program gamma successful test enables only exact activation", ProgramGammaControllerTests.SuccessfulTestEnablesExactActivation);
                Run("Program gamma incomplete completion never approves", ProgramGammaControllerTests.IncompleteCompletionsNeverApprove);
                Run("Program gamma proof rejects identity and settings changes", ProgramGammaControllerTests.IdentityAndSettingsChangesRejectProof);
                Run("Program gamma rechecks after UAC and test", ProgramGammaControllerTests.ChangesDuringTestOrAuthorizationRejectProof);
                Run("Program gamma Stop and Dispose preserve one-session boundary", ProgramGammaControllerTests.StopDisposeAndSingleSession);
                Run("Program gamma late Stop cannot restore approval", ProgramGammaControllerTests.StopDuringFinalValidationCannotRestoreProof);
                Run("Program gamma native withdrawal cannot be revived by late telemetry", ProgramGammaControllerTests.NativeWithdrawalCannotReactivate);
                Run("Program gamma test cannot survive a Windows identity change", ProgramGammaControllerTests.WindowsChangesRejectProof);
                Run("Program gamma arguments bind exact processes and bounded duration", ProgramGammaNativeContractTests.ArgumentIdentityAndDuration);
                Run("Program gamma native gates reject stale HDR and unsafe completion", ProgramGammaNativeContractTests.NativeCompletionGates);
                Run("Program gamma JSON is bounded and explicit", ProgramGammaNativeContractTests.JsonReplyValidation);
                Run("Program gamma UI wiring and offscreen layout", ProgramGammaUiTests.ListActionsAndOffscreenLayout);
                Run("Program gamma native manifest, x64 payload and write locks", ProgramGammaPayloadTests.ManifestAndLockedNativeFiles);
                Run("Program gamma UAC wait is cancellable and late handles are disposed", ProgramGammaRuntimeTests.AbandonedUacDoesNotHoldSession);
                Run("Program gamma heartbeat requires a responsive owner dispatcher", ProgramGammaRuntimeTests.UnresponsiveDispatcherWithdrawsHeartbeat);
                Run("Unsupported private build is rejected before opening native files", ProgramGammaRuntimeTests.UnsupportedBuildBlockedBeforeNativeFiles);
                Run("Setup manifest rejects unsafe or ambiguous entries", SetupTests.ManifestRejectsUnsafeEntries);
                Run("Setup extracts only the exact hash-verified payload", SetupTests.PackageExtractionVerifiesEveryFile);
                Run("Fresh setup registers only its own per-user state", SetupTests.FreshInstallRegistersOnlyOwnState);
                Run("Setup takes over an Inno installation without touching foreign files", SetupTests.UpgradeTakesOverInnoInstallation);
                Run("Native mismatch or stop failure leaves the installation unchanged", SetupTests.RejectedUpdatesChangeNothing);
                Run("A failed file replacement restores every previous file", SetupTests.FailedCopyRestoresPreviousFiles);
                Run("Uninstall removes only owned files, values and shortcuts", SetupTests.UninstallRemovesOnlyOwnedState);
                Run("Uninstall keeps its entry while owned files remain", SetupTests.UninstallKeepsEntryWhileOwnedFilesRemain);
                Run("Setup update removes files the package no longer contains", SetupTests.UpgradeRemovesObsoleteOwnedFiles);
                Run("A registration failure after copying is reported honestly", SetupTests.RegistrationFailureIsReportedHonestly);
                Run("Setup arguments, stop codes and folders are exact", SetupTests.ArgumentsAndStopCodesAreExact);
                Run("Setup window loads the shared theme in its own domain", SetupUiTests.WindowLoadsSharedThemeInBothModes);

                Console.WriteLine($"PASS: {Passed.Count} Tests");
                foreach (var name in Passed) Console.WriteLine("  ✓ " + name);
                return 0;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine("FAIL: " + ex);
                return 1;
            }
        }

        private static void Run(string name, Action test)
        {
            test();
            Passed.Add(name);
        }

        private static void TestAutostartCommand()
        {
            var path = @"C:\Program Files\HDR Calibrate\HDRCalibrate.exe";
            Assert(AutostartService.BuildCommandLine(path) ==
                @"""C:\Program Files\HDR Calibrate\HDRCalibrate.exe"" --tray --startup",
                "Autostart command does not quote the exact executable path and append --tray --startup.");

            var samplePath = @"C:\a.exe";
            var commandOverhead = AutostartService.BuildCommandLine(samplePath).Length
                - Path.GetFullPath(samplePath).Length;
            var maximumFileStemLength = 260 - commandOverhead - @"C:\".Length - ".exe".Length;
            var maximumPath = @"C:\" + new string('a', maximumFileStemLength) + ".exe";
            var excessivePath = @"C:\" + new string('a', maximumFileStemLength + 1) + ".exe";

            foreach (var invalidPath in new[]
            {
                @"relative\HDRCalibrate.exe",
                "C:\\bad\"path.exe",
                excessivePath
            })
            {
                var rejected = false;
                try
                {
                    AutostartService.BuildCommandLine(invalidPath);
                }
                catch (ArgumentException)
                {
                    rejected = true;
                }
                Assert(rejected, "An unsafe autostart executable path was accepted: " + invalidPath);
            }
            Assert(AutostartService.BuildCommandLine(maximumPath).Length == 260,
                "A valid 260-character autostart command was rejected.");
        }

        private static void TestAutostartToggle()
        {
            var store = new MemoryRunValueStore();
            var service = new AutostartService(store, @"C:\Apps\HDRCalibrate.exe");
            Assert(!service.IsEnabled(), "Autostart was enabled without a Run value.");

            service.SetEnabled(true);
            Assert(store.ValueName == AutostartService.ValueName, "Autostart used an unexpected Run value name.");
            Assert(store.Value == @"""C:\Apps\HDRCalibrate.exe"" --tray --startup", "Autostart wrote an unexpected command.");
            Assert(service.IsEnabled(), "Autostart did not recognize its exact Run command.");
            Assert(!service.NeedsMigration(), "The current startup command was marked as legacy.");

            store.Value = @"""C:\Apps\HDRCalibrate.exe"" --tray";
            Assert(service.IsEnabled(), "The legacy tray-only command was not recognized for safe migration.");
            Assert(service.NeedsMigration(), "The legacy tray-only command was not marked for migration.");
            service.SetEnabled(true);
            Assert(store.Value == @"""C:\Apps\HDRCalibrate.exe"" --tray --startup",
                "Re-enabling autostart did not migrate the legacy command.");

            store.Value = @"C:\Apps\HDRCalibrate.exe --tray --startup";
            Assert(!service.IsEnabled(), "Autostart accepted an unquoted executable command.");
            store.Value = @"""c:\Apps\HDRCalibrate.exe"" --tray --startup";
            Assert(!service.IsEnabled(), "Autostart accepted a command other than its exact normalized value.");
            service.SetEnabled(false);
            Assert(store.Value == null, "Disabling autostart did not remove the Run value.");
        }

        private static void TestAutostartUiFailure()
        {
            var service = new AutostartService(new ThrowingRunValueStore(), @"C:\Apps\HDRCalibrate.exe");
            var viewModel = new MainViewModel(service, new MemoryStartupActivationPolicyStore());
            Assert(!viewModel.IsAutostartEnabled, "An unreadable Run value was displayed as enabled.");
            Assert(viewModel.AutostartStatus.StartsWith("Status nicht verfügbar", StringComparison.Ordinal),
                "The autostart read error is not visible in the UI state.");

            viewModel.ToggleAutostartCommand.Execute(null);
            Assert(viewModel.IsError, "The autostart write error did not set the visible error state.");
            Assert(viewModel.StatusMessage.StartsWith("Autostart konnte nicht geändert werden", StringComparison.Ordinal),
                "The autostart write error is not understandable in the UI state.");
        }

        private static void TestStartupArguments()
        {
            Assert(StartupOptions.ShouldStartInTray(new[] { "--tray" }), "--tray was not recognized.");
            Assert(StartupOptions.ShouldStartInTray(new[] { "--TRAY" }), "--tray parsing is unexpectedly case-sensitive.");
            Assert(!StartupOptions.ShouldStartInTray(new[] { "--tray=true" }), "A non-exact tray argument was accepted.");
            Assert(!StartupOptions.ShouldStartInTray(null), "Null arguments enabled tray startup.");
            Assert(StartupOptions.ShouldExitExisting(new[] { "--exit-existing" }), "--exit-existing was not recognized.");
            Assert(!StartupOptions.ShouldExitExisting(new[] { "--exit" }), "A partial exit argument was accepted.");
            Assert(StartupOptions.ShouldActivateAtStartup(new[] { "--startup" }), "--startup was not recognized.");
            Assert(StartupOptions.ShouldActivateAtStartup(new[] { "--STARTUP" }), "--startup parsing is unexpectedly case-sensitive.");
            Assert(!StartupOptions.ShouldActivateAtStartup(new[] { "--startup=true" }), "A non-exact startup activation argument was accepted.");
            Assert(!StartupOptions.ShouldStartInTray(new[] { "--startup" }), "--startup unexpectedly implied tray mode.");
        }

        private static void TestSingleInstanceSignals()
        {
            var identity = "HDRCalibrate.Tests." + Guid.NewGuid().ToString("N");
            using (var activationReceived = new ManualResetEvent(false))
            using (var exitReceived = new ManualResetEvent(false))
            using (var primary = new SingleInstanceCoordinator(identity))
            {
                Assert(primary.TryAcquire(), "The first coordinator did not become primary.");
                primary.StartListening(
                    () => activationReceived.Set(),
                    () => exitReceived.Set());

                Exception workerError = null;
                var worker = new Thread(() =>
                {
                    try
                    {
                        using (var secondary = new SingleInstanceCoordinator(identity))
                        {
                            Assert(!secondary.TryAcquire(), "A second coordinator became primary.");
                            secondary.SignalActivation();
                            secondary.SignalExit();
                            Assert(!secondary.WaitForPrimaryExit(TimeSpan.FromMilliseconds(25)),
                                "The secondary acquired the mutex before primary shutdown.");
                        }
                    }
                    catch (Exception ex)
                    {
                        workerError = ex;
                    }
                });
                worker.Start();
                Assert(worker.Join(2000), "The secondary coordinator did not complete.");
                if (workerError != null) throw workerError;
                Assert(activationReceived.WaitOne(2000), "The activation signal was not received.");
                Assert(exitReceived.WaitOne(2000), "The exit signal was not received.");
            }
        }

        private static void TestExitRequestGate()
        {
            var gate = new ExitRequestGate();
            Assert(gate.Request(false), "An idle application rejected an exit request.");
            Assert(!gate.IsPending, "An idle exit request was marked pending.");
            Assert(!gate.Request(true), "A busy application accepted an unsafe exit request.");
            Assert(gate.IsPending, "The deferred exit request was not remembered.");
            Assert(!gate.CanComplete(true), "A deferred exit became ready while the operation was still busy.");
            Assert(gate.CanComplete(false), "A deferred exit did not become ready after the operation completed.");
            gate.Complete();
            Assert(!gate.IsPending, "The completed exit request remained pending.");
        }

        private static void TestGammaPresetCommands()
        {
            var viewModel = CreateIsolatedViewModel();
            viewModel.NeutralCommand.Execute(null);
            Assert(!viewModel.ApplySdrGammaCorrection, "Neutral must disable SDR gamma correction.");
            viewModel.SetGammaPresetCommand.Execute("2.4");
            Assert(viewModel.ApplySdrGammaCorrection, "A gamma preset must enable SDR gamma correction.");
            AssertClose(2.4, viewModel.Gamma, 1e-12, "Gamma preset value");
        }

        private static void TestDisplayDetection()
        {
            var displays = new DisplayService().GetActiveDisplays();
            Assert(displays.Count > 0, "No active display detected.");
            foreach (var display in displays)
            {
                Assert(!string.IsNullOrWhiteSpace(display.GdiDeviceName), "Display has no GDI name.");
                Console.WriteLine($"DISPLAY: {display.FriendlyName}; HDR active={display.HdrActive}; MHC2={display.Mhc2Supported}; LUT max={display.Mhc2LutEntries}; {display.BitDepthLabel}; SDR white={display.SdrWhiteLabel}; peak={display.ColorMetadata.MaxLuminanceNits:0.###} nit; full-frame={display.ColorMetadata.MaxFullFrameLuminanceNits:0.###} nit; profile={display.ProfileLabel}");
            }
        }

        private static void TestSdrAdjustmentMath()
        {
            const double encoded = 0.5;
            var neutral = new CalibrationSettings { ApplySdrGammaCorrection = false };
            AssertClose(
                SdrAdjustmentMath.SrgbToLinear(encoded),
                SdrAdjustmentMath.EvaluateGray(neutral, encoded),
                1e-12,
                "Neutral SDR sRGB decode");

            foreach (var gamma in new[] { 2.0, 2.2, 2.4, 2.6 })
            {
                var settings = new CalibrationSettings
                {
                    Gamma = gamma,
                    ApplySdrGammaCorrection = true
                };
                AssertClose(
                    Math.Pow(encoded, gamma),
                    SdrAdjustmentMath.EvaluateGray(settings, encoded),
                    1e-12,
                    "DWM SDR gamma " + gamma);
            }

            var adjusted = SdrAdjustmentMath.EvaluateRgb(
                new CalibrationSettings
                {
                    ApplySdrGammaCorrection = true,
                    Gamma = 2.2,
                    Brightness = 0.1,
                    Saturation = 0.0,
                    RedGain = 1.2,
                    GreenGain = 0.8,
                    BlueGain = 1.0
                },
                0.8,
                0.2,
                0.4);
            AssertClose(Math.Pow(0.8, 2.2) * 1.1, adjusted[0], 1e-12, "Safe red preview");
            AssertClose(Math.Pow(0.2, 2.2) * 1.1, adjusted[1], 1e-12, "Safe green preview");
            AssertClose(Math.Pow(0.4, 2.2) * 1.1, adjusted[2], 1e-12, "Safe blue preview");
        }

        // Synthetic fixtures need one consistent version/hash pair. Some tests mix
        // them with a real read-only preflight, so prefer the installed pinned build.
        private static readonly Lazy<VerifiedDwmCoreBuild> InstalledOrFirstPinnedBuild = new Lazy<VerifiedDwmCoreBuild>(() =>
        {
            var installed = DwmCoreInspector.InspectSystem();
            return DwmCoreInspector.VerifiedBuilds.FirstOrDefault(build =>
                    string.Equals(build.Version, installed.DwmCoreVersion, StringComparison.Ordinal)
                    && string.Equals(build.Sha256, installed.DwmCoreSha256, StringComparison.OrdinalIgnoreCase))
                ?? (installed.IsCompatible
                    ? new VerifiedDwmCoreBuild(installed.DwmCoreVersion, installed.DwmCoreSha256)
                    : DwmCoreInspector.VerifiedBuilds[0]);
        });

        private static VerifiedDwmCoreBuild TestDwmCoreBuild => InstalledOrFirstPinnedBuild.Value;

        private static void TestPinnedDwmCoreBuilds()
        {
            Assert(DwmCoreInspector.VerifiedBuilds.Count == 3
                && DwmCoreInspector.IsVerifiedBuild("10.0.26100.9278 (WinBuild.160101.0800)",
                    "40579ECFA394395677FEC84014C32BA5495F334B6D96C5653FD5CAA129DC1222")
                && DwmCoreInspector.IsVerifiedBuild("10.0.26100.9949 (WinBuild.160101.0800)",
                    "32fad20f0efe38789e20130881e5f003ad4d8283926546ba22f4fe72e510e932")
                && DwmCoreInspector.IsVerifiedBuild("10.0.26100.9949 (WinBuild.160101.0800)",
                    "A3C7441A4B53A302F836A3B9B04EFA343E320E2D0CFFCE730601F89689FB7B48"),
                "The checked 9278, 9949 (UBR 9711) and 9949 (UBR 9974) builds are not all listed.");
            // A version is only labelled checked together with its own file hash.
            Assert(!DwmCoreInspector.IsVerifiedBuild("10.0.26100.9278 (WinBuild.160101.0800)",
                    "32FAD20F0EFE38789E20130881E5F003AD4D8283926546BA22F4FE72E510E932")
                && !DwmCoreInspector.IsVerifiedBuild("10.0.26100.9949 (WinBuild.160101.0800)",
                    "40579ECFA394395677FEC84014C32BA5495F334B6D96C5653FD5CAA129DC1222")
                && !DwmCoreInspector.IsVerifiedBuild("10.0.26100.9711 (WinBuild.160101.0800)",
                    "32FAD20F0EFE38789E20130881E5F003AD4D8283926546BA22F4FE72E510E932")
                && !DwmCoreInspector.IsVerifiedBuild(null, null),
                "A version was labelled checked with another build's hash.");

            // The plan fingerprint binds to the build: identical writes on another
            // pinned build never reuse an approval.
            var image = new byte[64];
            image[10] = 1;
            var ranges = new[] { new DwmWriteRange { Offset = 10, Length = 1 } };
            var first = ComputePatchPlanFingerprint(DwmCoreInspector.VerifiedBuilds[0].Sha256, image, ranges);
            Assert(first == ComputePatchPlanFingerprint(DwmCoreInspector.VerifiedBuilds[0].Sha256.ToLowerInvariant(), image, ranges),
                "The plan fingerprint depends on hash letter case.");
            Assert(first != ComputePatchPlanFingerprint(DwmCoreInspector.VerifiedBuilds[1].Sha256, image, ranges),
                "Identical writes on two builds share one plan fingerprint.");

            var policy = StartupActivationPolicy.CreateFromSuccessfulTest(
                CreateTestStartupSettings(),
                CreateSuccessfulTimedTestResponse(CreateTestStartupPreflight()),
                "1.0.0.0", "1.0.0.0", false, CreateTestWindowsEnvironment(),
                new MutableWindowsEnvironmentIdentityProvider(CreateTestWindowsEnvironment()));
            Assert(StartupActivationPolicy.IsValidForCurrentBuild(policy, "1.0.0.0", "1.0.0.0",
                new MutableWindowsEnvironmentIdentityProvider(CreateTestWindowsEnvironment())),
                "A test on a checked build did not produce a valid startup approval.");

            // A Windows update with unchanged SDR shaders needs a new test, not a new version.
            var updatedEnvironment = CreateTestWindowsEnvironment();
            updatedEnvironment.UpdateBuildRevision += 1;
            updatedEnvironment.DwmCoreSha256 = new string('C', 64);
            var updatedPreflight = CreateTestStartupPreflight();
            updatedPreflight.DwmCoreVersion = "10.0.26100.9999 (WinBuild.160101.0800)";
            var updated = StartupActivationPolicy.CreateFromSuccessfulTest(
                CreateTestStartupSettings(),
                CreateSuccessfulTimedTestResponse(updatedPreflight),
                "1.0.0.0", "1.0.0.0", false, updatedEnvironment,
                new MutableWindowsEnvironmentIdentityProvider(updatedEnvironment));
            Assert(StartupActivationPolicy.IsValidForCurrentBuild(updated, "1.0.0.0", "1.0.0.0",
                new MutableWindowsEnvironmentIdentityProvider(updatedEnvironment)),
                "A successful test on a new Windows build did not produce a startup approval.");
            // The approval of the old build never carries over to the update.
            Assert(!StartupActivationPolicy.IsValidForCurrentBuild(policy, "1.0.0.0", "1.0.0.0",
                new MutableWindowsEnvironmentIdentityProvider(updatedEnvironment)),
                "A startup approval survived a Windows update without a new test.");
            policy.Enabled = true;
            Assert(StartupActivationPolicy.Evaluate(policy, true, "1.0.0.0", "1.0.0.0",
                    updatedPreflight, policy.SettingsFingerprint, true, false, null, false,
                    new MutableWindowsEnvironmentIdentityProvider(CreateTestWindowsEnvironment()))
                == StartupActivationDecision.ApprovalInvalid,
                "A startup approval accepted a preflight of another dwmcore version.");
        }

        private static void TestDwmCoreCompatibility()
        {
            var info = DwmCoreInspector.InspectSystem();
            Assert(info.IsCompatible, "Installed dwmcore.dll is not compatible: " + info.Reason);
            Assert(info.TargetShaderCount == 6, "Expected all six SDR target shaders, including FL10.");
            Assert(info.ValidatedSdrShaderCount == 6, "Expected exactly six profiled SDR exports.");
            Assert(info.ValidatedParentLibraryCount == 3, "Expected exactly three SDR profile libraries.");
            Assert(info.IsVerifiedBuild == DwmCoreInspector.IsVerifiedBuild(info.DwmCoreVersion, info.DwmCoreSha256),
                "The checked-build label does not match the version and SHA-256.");
            Assert(!string.IsNullOrWhiteSpace(info.DwmCoreVersion), "dwmcore.dll has no version.");
            Console.WriteLine("DWMCORE: " + info.DwmCoreVersion + (info.IsVerifiedBuild ? " (geprüft)" : " (neu)") + "; " + info.Reason);
        }

        private static void TestDwmCoreAlteredFileRejected()
        {
            var image = File.ReadAllBytes(DwmCoreInspector.GetSystemDwmCorePath());
            var path = Path.Combine(Path.GetTempPath(), "HDRCalibrate_DwmIdentity_" + Guid.NewGuid().ToString("N") + ".dll");
            try
            {
                // A Windows update that changes other code but not the SDR shader
                // manifest stays compatible; it is only no longer a checked build.
                var tail = (byte[])image.Clone();
                tail[tail.Length - 1] ^= 1;
                File.WriteAllBytes(path, tail);
                var result = DwmCoreInspector.InspectFile(path);
                Assert(result.IsCompatible && result.ValidatedSdrShaderCount == 6 && !result.IsVerifiedBuild,
                    "A change outside the SDR shader manifest was rejected or still labelled checked: " + result.Reason);
                Assert(DwmCoreInspector.VerifiedBuilds.All(build => !string.Equals(result.DwmCoreSha256, build.Sha256,
                    StringComparison.OrdinalIgnoreCase)), "Mutation did not change the whole-file fingerprint.");

                // One changed byte inside an SDR export (its name) breaks the manifest.
                var name = System.Text.Encoding.ASCII.GetBytes(D3DCompiler.AlphaFunctionName);
                var at = IndexOf(image, name);
                Assert(at > 0, "The SDR export name was not found in dwmcore.dll.");
                var shader = (byte[])image.Clone();
                shader[at] ^= 0x20;
                File.WriteAllBytes(path, shader);
                result = DwmCoreInspector.InspectFile(path);
                Assert(!result.IsCompatible && result.ValidatedSdrShaderCount == 0
                    && result.Reason.Contains("neue HDR-Calibrate-Version"),
                    "A changed SDR shader was accepted: " + result.Reason);
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        // Simulates Windows recompiling the FL10 alpha export: its compiler string
        // changes, so its checksum no longer matches the manifest. Optionally one
        // constant loses its role. All enclosing container checksums are renewed.
        private static byte[] CreateRecompiledImage(bool breakOffsetConstant)
        {
            var image = File.ReadAllBytes(DwmCoreInspector.GetSystemDwmCorePath());
            var blobs = DxbcContainer.FindAll(image);
            var export = blobs.Single(blob => string.Equals(DxbcContainer.GetStoredChecksumHex(image, blob),
                "4CDE30EDFF9BEE225DA9465FDF59CD84", StringComparison.OrdinalIgnoreCase));
            var creator = System.Text.Encoding.ASCII.GetBytes("HLSL Shader Compiler 10.1");
            var at = IndexOf(image, creator, export.Offset, export.Size);
            Assert(at > 0, "The compiler string of the FL10 alpha export was not found.");
            image[at + creator.Length - 1] = (byte)'2';
            if (breakOffsetConstant)
            {
                // 0.055 -> 0.056 in all three components: the sRGB offset disappears.
                var shader = export.GetChunk("SHDR");
                var from = BitConverter.GetBytes(0.055f);
                var to = BitConverter.GetBytes(0.056f);
                var needle = from.Concat(from).Concat(from).ToArray();
                var offset = IndexOf(image, needle, shader.DataOffset, shader.DataSize);
                Assert(offset > 0, "The sRGB offset constant was not found.");
                for (var component = 0; component < 3; component++)
                    Buffer.BlockCopy(to, 0, image, offset + component * 4, 4);
            }
            foreach (var blob in blobs.Where(blob => blob.Offset <= export.Offset && blob.EndOffset >= export.EndOffset)
                .OrderBy(blob => blob.Size))
                DxbcContainer.UpdateChecksum(image, blob);
            return image;
        }

        private static void TestRecompiledExportRecognized()
        {
            var path = Path.Combine(Path.GetTempPath(), "HDRCalibrate_Recompiled_" + Guid.NewGuid().ToString("N") + ".dll");
            try
            {
                var image = CreateRecompiledImage(false);
                File.WriteAllBytes(path, image);
                var result = DwmCoreInspector.InspectFile(path);
                Assert(result.IsCompatible && result.RecognizedShaderCount == 1 && result.ValidatedSdrShaderCount == 6,
                    "A recompiled SDR export with intact sRGB constants was not recognized: " + result.Reason);
                Assert(result.Reason.Contains("neu kompiliert") && result.Reason.Contains("nicht vorab geprüft"),
                    "The automatic recognition was not reported as unchecked.");
                var patched = DwmShaderRewriter.Rewrite(image, new CalibrationSettings { Gamma = 2.2, ApplySdrGammaCorrection = true },
                    out var report);
                Assert(report.PatchedShaderCount == 6 && report.PatchedConstantVectorCount == 24 && patched.Length == image.Length,
                    "The recompiled export was not patched exactly like a checked one.");
            }
            finally
            {
                if (File.Exists(path)) File.Delete(path);
            }
        }

        private static void TestRecompiledExportWithoutAnchorsRejected()
        {
            var image = CreateRecompiledImage(true);
            var rejected = false;
            try
            {
                DwmShaderRewriter.Rewrite(image, new CalibrationSettings { Gamma = 2.2, ApplySdrGammaCorrection = true }, out _);
            }
            catch (InvalidDataException ex)
            {
                rejected = ex.Message.Contains("sRGB-Offset");
            }
            Assert(rejected, "A recompiled export without the sRGB offset constant was patched.");

            // A constant moved into another operation keeps its bytes but loses its role.
            var moved = File.ReadAllBytes(DwmCoreInspector.GetSystemDwmCorePath());
            var blobs = DxbcContainer.FindAll(moved);
            var export = blobs.Single(blob => string.Equals(DxbcContainer.GetStoredChecksumHex(moved, blob),
                "4CDE30EDFF9BEE225DA9465FDF59CD84", StringComparison.OrdinalIgnoreCase));
            var shader = export.GetChunk("SHDR");
            var exponent = BitConverter.GetBytes(2.4f);
            var at = IndexOf(moved, exponent.Concat(exponent).Concat(exponent).ToArray(), shader.DataOffset, shader.DataSize);
            Assert(at > 4, "The exponent constant was not found.");
            // Turn its MUL into an ADD (opcode bits only, length unchanged).
            var instruction = shader.DataOffset + 8;
            while (true)
            {
                var token = BitConverter.ToUInt32(moved, instruction);
                var length = (int)((token >> 24) & 0x7F) * 4;
                Assert(length > 0, "The SHDR instruction stream could not be walked.");
                if (instruction < at && at < instruction + length)
                {
                    Assert((token & 0x7FF) == 56, "The exponent is not a MUL operand in the reference export.");
                    var changed = BitConverter.GetBytes((token & ~0x7FFu) | 0u);
                    Buffer.BlockCopy(changed, 0, moved, instruction, 4);
                    break;
                }
                instruction += length;
            }
            foreach (var blob in blobs.Where(blob => blob.Offset <= export.Offset && blob.EndOffset >= export.EndOffset)
                .OrderBy(blob => blob.Size))
                DxbcContainer.UpdateChecksum(moved, blob);
            rejected = false;
            try
            {
                DwmShaderRewriter.Rewrite(moved, new CalibrationSettings { Gamma = 2.2, ApplySdrGammaCorrection = true }, out _);
            }
            catch (InvalidDataException ex)
            {
                rejected = ex.Message.Contains("Exponent") && ex.Message.Contains("kein Operand");
            }
            Assert(rejected, "A constant outside its sRGB operation was patched.");
        }

        private static int IndexOf(byte[] haystack, byte[] needle, int start, int length)
        {
            for (var index = start; index <= start + length - needle.Length; index++)
            {
                var match = true;
                for (var offset = 0; offset < needle.Length && match; offset++)
                    match = haystack[index + offset] == needle[offset];
                if (match) return index;
            }
            return -1;
        }

        private static void TestComponentStoreDwmCoreCopies()
        {
            // Known Windows builds whose libraries differ (115/115/83 functions at
            // index 10/11 up to 139/139/107 at 16/17) around byte-identical SDR
            // exports. Copies kept in WinSxS are checked where present.
            var known = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
            {
                ["40579ECFA394395677FEC84014C32BA5495F334B6D96C5653FD5CAA129DC1222"] = "9278",
                ["32FAD20F0EFE38789E20130881E5F003AD4D8283926546BA22F4FE72E510E932"] = "9711",
                ["A3C7441A4B53A302F836A3B9B04EFA343E320E2D0CFFCE730601F89689FB7B48"] = "9974"
            };
            var store = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.Windows), "WinSxS");
            var checkedCopies = new List<string>();
            foreach (var directory in Directory.Exists(store)
                ? Directory.GetDirectories(store, "amd64_microsoft-windows-d..wmanager-compositor_31bf3856ad364e35_*")
                : new string[0])
            {
                var path = Path.Combine(directory, "dwmcore.dll");
                if (!File.Exists(path)) continue;
                string hash;
                using (var sha = System.Security.Cryptography.SHA256.Create())
                using (var stream = File.OpenRead(path))
                    hash = BitConverter.ToString(sha.ComputeHash(stream)).Replace("-", string.Empty);
                if (!known.TryGetValue(hash, out var build)) continue;
                var result = DwmCoreInspector.InspectFile(path);
                Assert(result.IsCompatible && result.ValidatedSdrShaderCount == 6 && result.ValidatedParentLibraryCount == 3,
                    "dwmcore.dll " + build + " was rejected although its SDR exports are unchanged: " + result.Reason);
                checkedCopies.Add(build);
            }
            Console.WriteLine("WINSXS DWMCORE: " + (checkedCopies.Count == 0 ? "no known copies" : string.Join(", ", checkedCopies)));
        }

        private static int IndexOf(byte[] haystack, byte[] needle)
        {
            for (var index = 0; index <= haystack.Length - needle.Length; index++)
            {
                var match = true;
                for (var offset = 0; offset < needle.Length && match; offset++)
                    match = haystack[index + offset] == needle[offset];
                if (match) return index;
            }
            return -1;
        }

        private static void TestDwmNonTargetShadersUnchanged()
        {
            var original = File.ReadAllBytes(DwmCoreInspector.GetSystemDwmCorePath());
            var targets = new HashSet<string>(new[]
            {
                "4CDE30EDFF9BEE225DA9465FDF59CD84",
                "7042A5DE5C816B2D89D14AD3CCD76569",
                "96E6D1589255ECCD1DD7D4DBEC54D285",
                "2126B037C1A2FBDDE355B6E6DD9CAF3C",
                "2C8926FFE229F05D967C72668DC3ADDB",
                "F693BFBBAF24B3D9366354BE8898A7F5"
            }, StringComparer.OrdinalIgnoreCase);
            var untouched = DxbcContainer.FindAll(original).Where(blob =>
                !blob.Chunks.Any(chunk => chunk.FourCc == "LIBF")
                && !targets.Contains(DxbcContainer.GetStoredChecksumHex(original, blob))).ToList();
            Assert(untouched.Count > 300, "The updated Windows image did not supply the expected non-target shader coverage.");
            foreach (var gamma in new[] { 2.0, 2.2, 2.4 })
            {
                var modified = DwmShaderRewriter.Rewrite(original,
                    new CalibrationSettings { Gamma = gamma, ApplySdrGammaCorrection = true }, out _);
                foreach (var blob in untouched)
                    for (var index = blob.Offset; index < blob.EndOffset; index++)
                        Assert(original[index] == modified[index],
                            "A non-target shader changed (HDR exports must remain byte-identical).");
            }
            Console.WriteLine("DWM NON-TARGETS: " + untouched.Count + " unchanged at gamma 2.0 / 2.2 / 2.4");
        }

        private static void TestDwmShaderRewrite()
        {
            var path = DwmCoreInspector.GetSystemDwmCorePath();
            var original = File.ReadAllBytes(path);
            var settings = new CalibrationSettings
            {
                Gamma = 2.4,
                ApplySdrGammaCorrection = true,
                Brightness = -0.05
            };
            var modified = DwmShaderRewriter.Rewrite(original, settings, out var report);

            Assert(report.PatchedShaderCount == 6, "Dry-run did not patch all six SDR shaders.");
            Assert(report.PatchedConstantVectorCount == 24, "Dry-run did not patch exactly 24 SHDR constant vectors.");
            Assert(report.ParentLibraryCount == 3, "Unexpected number of parent shader libraries.");
            Assert(report.ModifiedPageCount > 0, "Dry-run has no modified pages.");
            Assert(report.ChangedByteCount > 0 && report.ChangedByteCount < 512,
                "Constant patch changed an implausible number of bytes.");
            Assert(report.ModifiedRanges.Sum(range => range.Length) == report.ChangedByteCount,
                "Byte-range report does not match its changed-byte count.");
            Assert(report.ModifiedRanges.All(range => range.Offset >= 0 && range.Length > 0
                && range.Offset <= original.Length - range.Length), "A byte-range lies outside dwmcore.dll.");
            for (var rangeIndex = 1; rangeIndex < report.ModifiedRanges.Count; rangeIndex++)
                Assert(report.ModifiedRanges[rangeIndex - 1].Offset + report.ModifiedRanges[rangeIndex - 1].Length
                    < report.ModifiedRanges[rangeIndex].Offset, "Byte-ranges overlap or include unchanged bytes.");
            Assert(modified.Length == original.Length, "Mapped image size changed during rewrite.");
            Assert(!ReferenceEquals(modified, original), "Rewrite modified the source buffer in-place.");
            Assert(DwmShaderRewriter.FindModifiedPages(original, modified).SequenceEqual(report.ModifiedPageOffsets), "Modified-page report differs from byte comparison.");

            var originalBlobs = DxbcContainer.FindAll(original);
            var targets = new[]
            {
                "4CDE30EDFF9BEE225DA9465FDF59CD84",
                "7042A5DE5C816B2D89D14AD3CCD76569",
                "96E6D1589255ECCD1DD7D4DBEC54D285",
                "2126B037C1A2FBDDE355B6E6DD9CAF3C",
                "2C8926FFE229F05D967C72668DC3ADDB",
                "F693BFBBAF24B3D9366354BE8898A7F5"
            };
            foreach (var checksum in targets)
            {
                var originalBlob = originalBlobs.Single(blob => string.Equals(
                    DxbcContainer.GetStoredChecksumHex(original, blob), checksum, StringComparison.OrdinalIgnoreCase));
                DxbcBlob patchedBlob;
                Assert(DxbcContainer.TryParse(modified, originalBlob.Offset, out patchedBlob),
                    "Patched target cannot be parsed at its original address.");
                Assert(originalBlob.Size == patchedBlob.Size, "Patched target changed its fixed LIBF slot size.");
                Assert(originalBlob.Chunks.Select(chunk => chunk.FourCc)
                    .SequenceEqual(patchedBlob.Chunks.Select(chunk => chunk.FourCc)),
                    "Patched target changed its chunk order.");
                for (var index = 0; index < originalBlob.Chunks.Count; index++)
                {
                    var before = originalBlob.Chunks[index];
                    var after = patchedBlob.Chunks[index];
                    Assert(before.HeaderOffset - originalBlob.Offset == after.HeaderOffset - patchedBlob.Offset,
                        "Patched target moved a chunk header.");
                    Assert(before.DataOffset - originalBlob.Offset == after.DataOffset - patchedBlob.Offset,
                        "Patched target moved a chunk payload.");
                    Assert(before.DataSize == after.DataSize, "Patched target changed a fixed chunk size.");
                }
                foreach (var fourCc in originalBlob.Chunks.Select(chunk => chunk.FourCc).Where(name => name != "SHDR"))
                    AssertChunkBytesEqual(original, originalBlob.GetChunk(fourCc), modified, patchedBlob.GetChunk(fourCc),
                        "Constant patch changed the " + fourCc + " chunk.");
                if (originalBlob.GetChunk("Aon9") != null)
                    Assert(BitConverter.ToUInt32(original, originalBlob.GetChunk("Aon9").DataOffset + 36)
                    == BitConverter.ToUInt32(modified, patchedBlob.GetChunk("Aon9").DataOffset + 36),
                    "Patched target changed the 9.1/9.3 Aon9 profile token.");
                Assert(DxbcContainer.VerifyChecksum(modified, patchedBlob), "Patched target checksum is invalid.");
                Assert(!string.Equals(DxbcContainer.GetStoredChecksumHex(modified, patchedBlob), checksum,
                    StringComparison.OrdinalIgnoreCase), "Patched target still has the original checksum.");
                D3DCompiler.ValidateDxbc(DxbcContainer.Slice(modified, patchedBlob), "fixed-layout patched target");
            }

        }

        private static void TestDwmShaderAbiMismatchRejected()
        {
            var original = File.ReadAllBytes(DwmCoreInspector.GetSystemDwmCorePath());
            var corrupted = (byte[])original.Clone();
            var target = DxbcContainer.FindAll(original).Single(blob => string.Equals(
                DxbcContainer.GetStoredChecksumHex(original, blob),
                "2126B037C1A2FBDDE355B6E6DD9CAF3C",
                StringComparison.OrdinalIgnoreCase));
            corrupted[target.GetChunk("SHDR").DataOffset + 12] ^= 0x01;

            var rejected = false;
            try
            {
                DwmShaderRewriter.Rewrite(corrupted, new CalibrationSettings
                {
                    Gamma = 2.2,
                    ApplySdrGammaCorrection = true
                }, out _);
            }
            catch (InvalidDataException)
            {
                rejected = true;
            }
            Assert(rejected, "A non-whitelisted target byte sequence was accepted.");
        }

        private static void TestDwmShaderRewriteBoundaryMatrix()
        {
            var original = File.ReadAllBytes(DwmCoreInspector.GetSystemDwmCorePath());
            foreach (var gamma in new[] { 1.8, 2.0, 2.2, 2.4, 2.6 })
            {
                foreach (var brightness in new[] { -0.2, 0.0, 0.2 })
                {
                    var modified = DwmShaderRewriter.Rewrite(original, new CalibrationSettings
                    {
                        Gamma = gamma,
                        Brightness = brightness,
                        ApplySdrGammaCorrection = true
                    }, out var report);
                    Assert(modified.Length == original.Length, "Boundary rewrite changed module size.");
                    Assert(report.PatchedShaderCount == 6, "Boundary rewrite target count changed.");
                    Assert(report.PatchedConstantVectorCount == 24, "Boundary rewrite constant count changed.");
                    Assert(report.ParentLibraryCount == 3, "Boundary rewrite parent count changed.");
                    Assert(report.ModifiedPageCount > 0, "Boundary rewrite produced no changed pages.");
                }
            }
        }

        private static void TestUnsupportedDwmSettings()
        {
            var rejected = false;
            try
            {
                DwmShaderRewriter.ValidateSupportedSettings(new CalibrationSettings
                {
                    Gamma = 2.2,
                    ApplySdrGammaCorrection = true,
                    Saturation = 1.1
                });
            }
            catch (NotSupportedException)
            {
                rejected = true;
            }
            Assert(rejected, "A full-shader color adjustment reached the constant-only patch path.");
        }

        private static void TestDwmPreflight()
        {
            var response = new DwmPatchEngine().Preflight(new CalibrationSettings
            {
                Gamma = 2.2,
                ApplySdrGammaCorrection = true
            });
            Assert(response.Success, "Read-only DWM preflight failed: " + response.Message);
            Assert(response.PatchedShaderCount == 6, "Preflight did not validate all six patch targets.");
            Assert(response.PatchedConstantVectorCount == 24, "Preflight did not validate 24 constant vectors.");
            Assert(response.ModifiedPageCount > 0, "Preflight found no changed pages.");
            Assert(IsUppercaseSha256(response.PatchPlanFingerprint),
                "Preflight did not return a valid patch-plan fingerprint.");

            // Neutral values check the system only: compatible, but no write plan.
            var neutral = new DwmPatchEngine().Preflight(new CalibrationSettings());
            Assert(neutral.Success && neutral.DwmCoreVersion == response.DwmCoreVersion,
                "A neutral preflight reported a compatible DWM as incompatible: " + neutral.Message);
            Assert(string.IsNullOrEmpty(neutral.PatchPlanFingerprint) && neutral.PatchedConstantVectorCount == 0,
                "Neutral settings unexpectedly produced a persistent patch plan.");

            // After a reset the sliders are neutral; choosing a gamma must allow a test at once.
            // The factory selects an HDR display with gamma 2.4.
            var viewModel = CreateCooldownViewModel(new MemoryStartupActivationPolicyStore(),
                CreateTestWindowsEnvironment(), () => TimeSpan.Zero);
            viewModel.ApplySdrGammaCorrection = false;
            SetPrivateField(viewModel, "_preflight", neutral);
            Assert(!viewModel.CanTest, "Neutral sliders offered a timed test.");
            viewModel.Gamma = 2.2;
            Assert(viewModel.CanTest, "A gamma chosen after a neutral detection still needed a new detection.");
        }

        private static void TestDwmPatchPlanFingerprint()
        {
            var engine = new DwmPatchEngine();
            var gamma22 = new CalibrationSettings
            {
                Gamma = 2.2,
                Brightness = 0.05,
                ApplySdrGammaCorrection = true
            };
            var first = engine.Preflight(gamma22);
            var second = engine.Preflight(gamma22.Clone());
            var different = engine.Preflight(new CalibrationSettings
            {
                Gamma = 2.4,
                Brightness = 0.05,
                ApplySdrGammaCorrection = true
            });

            Assert(first.Success && second.Success && different.Success,
                "Patch-plan fingerprint dry-runs did not all pass preflight.");
            Assert(IsUppercaseSha256(first.PatchPlanFingerprint),
                "Patch-plan fingerprint is not an uppercase SHA-256 value.");
            Assert(first.PatchPlanFingerprint == second.PatchPlanFingerprint,
                "The same settings produced different patch-plan fingerprints.");
            Assert(first.PatchPlanFingerprint != different.PatchPlanFingerprint,
                "Different gamma settings produced the same patch-plan fingerprint.");
        }

        private static void TestMappedDwmPatchPlanFingerprint()
        {
            var settings = new CalibrationSettings
            {
                Gamma = 2.2,
                Brightness = 0.05,
                ApplySdrGammaCorrection = true
            };
            var diskImage = File.ReadAllBytes(DwmCoreInspector.GetSystemDwmCorePath());
            var modifiedDiskImage = DwmShaderRewriter.Rewrite(
                diskImage,
                settings,
                out var diskReport);
            var mappedImage = MapPortableExecutableImage(diskImage);
            var modifiedMappedImage = DwmShaderRewriter.Rewrite(
                mappedImage,
                settings,
                out var mappedReport);

            Assert(diskReport.PatchedShaderCount == mappedReport.PatchedShaderCount
                && diskReport.PatchedConstantVectorCount == mappedReport.PatchedConstantVectorCount
                && diskReport.ParentLibraryCount == mappedReport.ParentLibraryCount
                && diskReport.ChangedByteCount == mappedReport.ChangedByteCount,
                "The mapped DWM image produced a different patch plan than the file image.");
            Assert(diskReport.ModifiedRanges.Count == mappedReport.ModifiedRanges.Count,
                "The mapped DWM image produced a different number of write ranges.");
            for (var index = 0; index < diskReport.ModifiedRanges.Count; index++)
            {
                var diskRange = diskReport.ModifiedRanges[index];
                var mappedRange = mappedReport.ModifiedRanges[index];
                Assert(diskRange.Offset == mappedRange.Offset
                    && diskRange.Length == mappedRange.Length,
                    "A mapped DWM write range does not use the file-image offset and length.");
            }

            var systemSha256 = DwmCoreInspector.InspectSystem().DwmCoreSha256;
            var diskFingerprint = ComputePatchPlanFingerprint(systemSha256, modifiedDiskImage, diskReport.ModifiedRanges);
            var mappedFingerprint = ComputePatchPlanFingerprint(systemSha256, modifiedMappedImage, mappedReport.ModifiedRanges);
            Assert(diskFingerprint == mappedFingerprint,
                "The mapped DWM image patch fingerprint differs from the preflight file-image fingerprint.");
            var preflight = new DwmPatchEngine().Preflight(settings);
            Assert(preflight.Success && preflight.PatchPlanFingerprint == diskFingerprint,
                "DWM preflight did not publish the verified file-image patch fingerprint.");
        }

        private static void TestTimedDwmTestSequence()
        {
            TimedDwmTestRunner.ValidateSettings(
                new CalibrationSettings { Gamma = 2.4, ApplySdrGammaCorrection = true });
            Assert(TimedDwmTestRunner.DurationMilliseconds == 5000, "Timed test is not fixed at five seconds.");
            Assert(TimedDwmTestRunner.SetupDeadlineMilliseconds > TimedDwmTestRunner.DurationMilliseconds,
                "Setup deadline does not protect a hung patch worker.");
            Assert(TimedDwmTestRunner.IsValidCorrelationToken(Guid.NewGuid().ToString("N")),
                "A generated correlation token was rejected.");
            Assert(!TimedDwmTestRunner.IsValidCorrelationToken("not-a-token"),
                "An invalid correlation token was accepted.");
            var now = DateTime.UtcNow;
            Assert(TimedDwmTestRunner.GetRemainingDurationMilliseconds(now.AddMilliseconds(-1250).Ticks, now) == 3750,
                "Timed test did not compensate elapsed activation time.");
        }

        private static void TestTimedDwmTestFailureReset()
        {
            Assert((int)DwmPatchCommand.Unknown == 0, "Unknown is not the default DWM command.");
            Assert((DwmPatchCommand)new DwmPatchRequest().Command == DwmPatchCommand.Unknown,
                "A request without an explicit command does not fail closed.");
            Assert((int)DwmPatchCommand.Apply != 0 && (int)DwmPatchCommand.TimedTest != 0,
                "A mutating DWM command still uses the default enum value.");
            Assert((int)DwmPatchCommand.SupervisedApply != 0
                && (int)DwmPatchCommand.SupervisedApplyWorker != 0
                && (int)DwmPatchCommand.SupervisedApplyWatchdog != 0,
                "A supervised persistent command uses the default enum value.");
            Assert(!string.IsNullOrWhiteSpace(DwmPatchSafety.PatchImplementationId),
                "The persistent patch implementation has no versioned identity.");
        }

        private static void TestTimedDwmTestTimingCompensation()
        {
            var applied = new DwmPatchResponse
            {
                Success = true,
                DwmProcessId = 100,
                DwmStartTimeUtcTicks = 1000,
                PatchActivatedUtcTicks = DateTime.UtcNow.AddSeconds(-5).Ticks,
                PatchedShaderCount = 4,
                PatchedConstantVectorCount = 16,
                ModifiedPageCount = 6,
                DwmCoreVersion = TestDwmCoreBuild.Version,
                PatchPlanFingerprint = new string('A', 64)
            };
            var reset = new DwmPatchResponse
            {
                Success = true,
                DwmProcessId = 101,
                DwmStartTimeUtcTicks = 2000,
                WatchdogResetUtcTicks = DateTime.UtcNow.Ticks
            };
            var combined = TimedDwmTestRunner.Combine(applied, reset, 5000);
            Assert(combined.Success && combined.WatchdogArmed, "A valid watchdog result was not accepted.");
            Assert(combined.TestedDwmProcessId == 100 && combined.DwmProcessId == 101,
                "The tested and reset DWM identities were not preserved.");
            Assert(combined.PatchPlanFingerprint == applied.PatchPlanFingerprint,
                "The timed-test result lost its exact patch-plan fingerprint.");

            var rejectedSameIdentity = false;
            try
            {
                TimedDwmTestRunner.Combine(applied, new DwmPatchResponse
                {
                    Success = true,
                    DwmProcessId = 100,
                    DwmStartTimeUtcTicks = 1000
                }, 5000);
            }
            catch (InvalidOperationException)
            {
                rejectedSameIdentity = true;
            }
            Assert(rejectedSameIdentity, "A reset without a new DWM identity was accepted.");
        }

        private static void TestSupervisedApplyProtocol()
        {
            const string token = "0123456789ABCDEF0123456789ABCDEF";
            var activation = CreateSuccessfulSupervisedApplyResponse(token);
            var worker = CopySupervisedApplyResponse(activation);
            var commit = SupervisedApplyProtocol.CreateCommit(activation, token);

            Assert(commit.Success && commit.WatchdogArmed,
                "Creating the commit lost the successful watchdog evidence.");
            Assert(commit.CorrelationToken == token
                && commit.DwmProcessId == activation.DwmProcessId
                && commit.DwmStartTimeUtcTicks == activation.DwmStartTimeUtcTicks
                && commit.PatchActivatedUtcTicks == activation.PatchActivatedUtcTicks
                && commit.DwmCoreVersion == activation.DwmCoreVersion
                && commit.PatchPlanFingerprint == activation.PatchPlanFingerprint,
                "The commit was not bound to the exact activation identity.");
            Assert(SupervisedApplyProtocol.IsValidCommit(token, activation, worker, commit),
                "An exact activation, worker and commit handshake was rejected.");

            AssertInvalidData(
                () => SupervisedApplyProtocol.ValidateCommittedApply(token, activation, commit),
                "A commit without independent acceptance was treated as complete.");
            commit.CommitAccepted = true;
            SupervisedApplyProtocol.ValidateCommittedApply(token, activation, commit);
        }

        private static void TestSupervisedApplyProtocolRejections()
        {
            const string token = "0123456789ABCDEF0123456789ABCDEF";
            const string otherToken = "FEDCBA9876543210FEDCBA9876543210";

            AssertRejectedSupervisedMutation(token, response => response.CorrelationToken = otherToken,
                "A worker with the wrong correlation token was accepted.");
            AssertRejectedSupervisedMutation(token, response => response.DwmProcessId++,
                "A worker from a different DWM process was accepted.");
            AssertRejectedSupervisedMutation(token, response => response.DwmStartTimeUtcTicks++,
                "A worker with a different DWM start time was accepted.");
            AssertRejectedSupervisedMutation(token, response => response.PatchActivatedUtcTicks++,
                "A worker with a different patch activation timestamp was accepted.");
            AssertRejectedSupervisedMutation(token, response => response.PatchPlanFingerprint = new string('B', 64),
                "A worker with a different patch-plan hash was accepted.");
            AssertRejectedSupervisedMutation(token, response => response.DwmCoreVersion += ".tampered",
                "A worker with a different DWM module version was accepted.");
            AssertRejectedSupervisedMutation(token, response => response.WatchdogArmed = false,
                "A worker without watchdog confirmation was accepted.");
            AssertRejectedSupervisedMutation(token, response => response.Success = false,
                "A worker without a success result was accepted.");

            var activation = CreateSuccessfulSupervisedApplyResponse(token);
            var worker = CopySupervisedApplyResponse(activation);
            var commit = SupervisedApplyProtocol.CreateCommit(activation, token);
            Assert(!SupervisedApplyProtocol.IsValidCommit(otherToken, activation, worker, commit),
                "A caller-provided token different from the handshake was accepted.");

            commit.Success = false;
            Assert(!SupervisedApplyProtocol.IsValidCommit(token, activation, worker, commit),
                "An unsuccessful commit was accepted.");
            commit.Success = true;
            commit.WatchdogArmed = false;
            Assert(!SupervisedApplyProtocol.IsValidCommit(token, activation, worker, commit),
                "A commit without watchdog confirmation was accepted.");

            activation = CreateSuccessfulSupervisedApplyResponse(token);
            activation.PatchPlanFingerprint = new string('a', 64);
            Assert(!SupervisedApplyProtocol.IsValidCommit(
                    token,
                    activation,
                    CopySupervisedApplyResponse(activation),
                    CopySupervisedApplyResponse(activation)),
                "A lowercase or otherwise non-canonical SHA-256 fingerprint was accepted.");

            activation = CreateSuccessfulSupervisedApplyResponse(token);
            activation.DwmProcessId = 0;
            Assert(!SupervisedApplyProtocol.IsValidCommit(
                    token,
                    activation,
                    CopySupervisedApplyResponse(activation),
                    CopySupervisedApplyResponse(activation)),
                "An activation without a DWM process identity was accepted.");

            activation = CreateSuccessfulSupervisedApplyResponse(token);
            activation.DwmStartTimeUtcTicks = DateTime.MinValue.Ticks;
            Assert(!SupervisedApplyProtocol.IsValidCommit(
                    token,
                    activation,
                    CopySupervisedApplyResponse(activation),
                    CopySupervisedApplyResponse(activation)),
                "An activation without a DWM start time was accepted.");

            activation = CreateSuccessfulSupervisedApplyResponse(token);
            activation.PatchActivatedUtcTicks = DateTime.MinValue.Ticks;
            Assert(!SupervisedApplyProtocol.IsValidCommit(
                    token,
                    activation,
                    CopySupervisedApplyResponse(activation),
                    CopySupervisedApplyResponse(activation)),
                "An activation without a patch timestamp was accepted.");
        }

        private static void AssertRejectedSupervisedMutation(
            string token,
            Action<DwmPatchResponse> mutateResponse,
            string message)
        {
            var activation = CreateSuccessfulSupervisedApplyResponse(token);
            var worker = CopySupervisedApplyResponse(activation);
            var commit = SupervisedApplyProtocol.CreateCommit(activation, token);
            mutateResponse(activation);
            Assert(!SupervisedApplyProtocol.IsValidCommit(token, activation, worker, commit),
                message + " (activation)");

            activation = CreateSuccessfulSupervisedApplyResponse(token);
            worker = CopySupervisedApplyResponse(activation);
            commit = SupervisedApplyProtocol.CreateCommit(activation, token);
            mutateResponse(worker);
            Assert(!SupervisedApplyProtocol.IsValidCommit(token, activation, worker, commit),
                message + " (worker)");

            activation = CreateSuccessfulSupervisedApplyResponse(token);
            worker = CopySupervisedApplyResponse(activation);
            commit = SupervisedApplyProtocol.CreateCommit(activation, token);
            mutateResponse(commit);
            Assert(!SupervisedApplyProtocol.IsValidCommit(token, activation, worker, commit),
                message + " (commit)");
        }

        private static void TestDwmStatePersistence()
        {
            var directory = Path.Combine(Path.GetTempPath(), "HDRCalibrate_StateTest_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                var store = new DwmStateStore(directory);
                var expected = new PersistedDwmState
                {
                    WasApplied = true,
                    DwmProcessId = 1234,
                    DwmStartTimeUtcTicks = 5678,
                    SessionId = 9,
                    DwmCoreVersion = "test",
                    AppliedUtc = new DateTime(638000000000000000, DateTimeKind.Utc),
                    PatchPlanFingerprint = new string('B', 64),
                    Settings = new CalibrationSettings { Gamma = 2.4, ApplySdrGammaCorrection = true }
                };
                store.Save(expected);
                var actual = store.Load();
                Assert(actual != null && actual.WasApplied, "DWM state was not loaded.");
                Assert(actual.DwmProcessId == expected.DwmProcessId, "DWM PID was not persisted.");
                Assert(actual.PatchPlanFingerprint == expected.PatchPlanFingerprint,
                    "DWM patch-plan fingerprint was not persisted.");
                AssertClose(expected.Settings.Gamma, actual.Settings.Gamma, 1e-12, "Persisted DWM gamma");
                expected.DwmProcessId = 4321;
                store.Save(expected);
                Assert(store.Load().DwmProcessId == 4321, "DWM state was not atomically replaced.");
                store.Clear();
                Assert(store.Load() == null, "DWM state was not cleared.");
            }
            finally
            {
                var statePath = Path.Combine(directory, "dwm-state.xml");
                var backupPath = statePath + ".bak";
                var temporaryPath = statePath + ".tmp";
                if (File.Exists(statePath)) File.Delete(statePath);
                if (File.Exists(backupPath)) File.Delete(backupPath);
                if (File.Exists(temporaryPath)) File.Delete(temporaryPath);
                if (Directory.Exists(directory)) Directory.Delete(directory, false);
            }
        }

        private static void TestStartupActivationPolicy()
        {
            var settings = new CalibrationSettings
            {
                Gamma = 2.4,
                Brightness = 0.05,
                ApplySdrGammaCorrection = true
            };
            var preflight = new DwmPatchEngine().Preflight(settings);
            Assert(preflight.Success && IsUppercaseSha256(preflight.PatchPlanFingerprint),
                "Startup policy preflight failed.");

            var timedTest = CreateSuccessfulTimedTestResponse(preflight);
            var windowsEnvironment = CreateTestWindowsEnvironment();
            var windowsEnvironmentProvider = new MutableWindowsEnvironmentIdentityProvider(windowsEnvironment);
            var policy = StartupActivationPolicy.CreateFromSuccessfulTest(
                settings,
                timedTest,
                "1.5.0.0",
                "1.5.0.0",
                false,
                windowsEnvironment,
                windowsEnvironmentProvider);
            Assert(!policy.Enabled, "A successful test silently enabled startup activation.");
            Assert(policy.WatchdogResetConfirmed, "Startup approval lost the watchdog reset proof.");
            Assert(policy.SettingsFingerprint == CalibrationSettingsIdentity.Compute(settings),
                "Startup approval is not bound to every calibration setting.");
            var settingsFingerprint = CalibrationSettingsIdentity.Compute(settings);

            var activeState = new PersistedDwmState
            {
                WasApplied = true,
                DwmProcessId = 123,
                DwmStartTimeUtcTicks = 456,
                PatchPlanFingerprint = preflight.PatchPlanFingerprint,
                Settings = settings.Clone()
            };
            Assert(StartupActivationPolicy.CanEnable(
                    policy, "1.5.0.0", "1.5.0.0", preflight, settingsFingerprint, activeState, true,
                    windowsEnvironmentProvider),
                "Exact tested and applied settings could not enable startup activation.");
            Assert(!StartupActivationPolicy.CanEnable(
                    policy, "1.5.1.0", "1.5.0.0", preflight, settingsFingerprint, activeState, true,
                    windowsEnvironmentProvider),
                "A different application version reused a startup approval.");

            activeState.Settings.Gamma = 2.2;
            Assert(!StartupActivationPolicy.CanEnable(
                    policy, "1.5.0.0", "1.5.0.0", preflight, settingsFingerprint, activeState, true,
                    windowsEnvironmentProvider),
                "Different applied settings reused a startup approval.");
            activeState.Settings = settings.Clone();

            var differentSettings = settings.Clone();
            differentSettings.Gamma = 2.2;
            var differentSettingsPreflight = new DwmPatchEngine().Preflight(differentSettings);
            Assert(differentSettingsPreflight.Success, "Mismatched-settings preflight failed unexpectedly.");
            differentSettingsPreflight.PatchPlanFingerprint = preflight.PatchPlanFingerprint;
            var differentSettingsFingerprint = CalibrationSettingsIdentity.Compute(differentSettings);
            Assert(!StartupActivationPolicy.CanEnable(
                    policy, "1.5.0.0", "1.5.0.0", differentSettingsPreflight,
                    differentSettingsFingerprint, activeState, true, windowsEnvironmentProvider),
                "A preflight for different settings was accepted after its plan hash was spoofed.");

            policy.Enabled = true;
            Assert(StartupActivationPolicy.Evaluate(
                    policy, false, "1.5.0.0", "1.5.0.0", preflight, settingsFingerprint,
                    true, false, activeState, false, windowsEnvironmentProvider) == StartupActivationDecision.NotStartupLaunch,
                "A normal launch was allowed to auto-activate DWM.");
            Assert(StartupActivationPolicy.Evaluate(
                    policy, true, "1.5.0.0", "1.5.0.0", preflight, settingsFingerprint,
                    true, false, activeState, true, windowsEnvironmentProvider) == StartupActivationDecision.AlreadyActive,
                "An already active exact DWM state was not treated as a no-op.");
            Assert(StartupActivationPolicy.Evaluate(
                    policy, true, "1.5.0.0", "1.5.0.0", preflight, settingsFingerprint,
                    true, false, activeState, false, windowsEnvironmentProvider) == StartupActivationDecision.Ready,
                "A valid startup approval was not ready when DWM needed activation.");
            Assert(StartupActivationPolicy.Evaluate(
                    policy, true, "1.5.0.0", "1.5.0.0", preflight, settingsFingerprint,
                    false, false, activeState, false, windowsEnvironmentProvider) == StartupActivationDecision.HdrUnavailable,
                "Startup activation did not fail closed without an HDR display.");
            Assert(StartupActivationPolicy.Evaluate(
                    policy, true, "1.5.0.0", "1.5.0.0", preflight, settingsFingerprint,
                    true, true, activeState, false, windowsEnvironmentProvider) == StartupActivationDecision.DisplayRestricted,
                "Startup activation ignored an Advanced Color policy restriction.");

            var blockedPreflight = CopyPreflight(preflight);
            blockedPreflight.LivePatchBlocked = true;
            Assert(StartupActivationPolicy.Evaluate(
                    policy, true, "1.5.0.0", "1.5.0.0", blockedPreflight, settingsFingerprint,
                    true, false, activeState, false, windowsEnvironmentProvider) == StartupActivationDecision.LivePatchBlocked,
                "Startup activation ignored the live-patch safety gate.");
            Assert(StartupActivationPolicy.Evaluate(
                    policy, true, "1.5.1.0", "1.5.0.0", preflight, settingsFingerprint,
                    true, false, activeState, false, windowsEnvironmentProvider) == StartupActivationDecision.ApprovalInvalid,
                "Startup activation reused approval across application versions.");
            Assert(StartupActivationPolicy.Evaluate(
                    policy, true, "1.5.0.0", "1.5.0.0", differentSettingsPreflight,
                    differentSettingsFingerprint, true, false, activeState, false, windowsEnvironmentProvider)
                    == StartupActivationDecision.ApprovalInvalid,
                "Startup activation accepted a preflight produced for different settings.");

            AssertStartupTestDuration(settings, preflight,
                TimedDwmTestRunner.DurationMilliseconds - 1, false);
            AssertStartupTestDuration(settings, preflight,
                TimedDwmTestRunner.DurationMilliseconds, true);
            AssertStartupTestDuration(settings, preflight,
                TimedDwmTestRunner.DurationMilliseconds + 1, true);
            AssertStartupTestDuration(settings, preflight,
                TimedDwmTestRunner.DurationMilliseconds + 1000, true);
            AssertStartupTestDuration(settings, preflight,
                TimedDwmTestRunner.DurationMilliseconds + 1001, false);
        }

        private static void TestStartupActivationPolicyPersistence()
        {
            var directory = Path.Combine(
                Path.GetTempPath(),
                "HDRCalibrate_StartupPolicyTest_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            var store = new StartupActivationPolicyStore(directory);
            try
            {
                var settings = new CalibrationSettings
                {
                    Gamma = 2.2,
                    Brightness = -0.03,
                    ApplySdrGammaCorrection = true
                };
                var preflight = new DwmPatchEngine().Preflight(settings);
                Assert(preflight.Success, "Startup policy persistence preflight failed.");
                var windowsEnvironment = CreateTestWindowsEnvironment();
                var policy = StartupActivationPolicy.CreateFromSuccessfulTest(
                    settings,
                    CreateSuccessfulTimedTestResponse(preflight),
                    "1.5.0.0",
                    "1.5.0.0",
                    false,
                    windowsEnvironment,
                    new MutableWindowsEnvironmentIdentityProvider(windowsEnvironment));

                store.Save(policy);
                var loaded = store.Load();
                Assert(loaded != null && loaded.SettingsFingerprint == policy.SettingsFingerprint,
                    "Startup activation policy was not loaded after atomic save.");
                Assert(loaded.SchemaVersion == StartupActivationPolicy.CurrentSchemaVersion
                    && loaded.WindowsEnvironment != null
                    && loaded.WindowsEnvironment.Matches(windowsEnvironment),
                    "Atomic persistence did not round-trip the complete tested Windows identity.");
                policy.Enabled = true;
                store.Save(policy);
                Assert(store.Load().Enabled, "Enabled startup activation policy was not atomically replaced.");

                File.WriteAllText(store.PolicyPath, "<not-valid-policy>");
                var rejectedCorruption = false;
                try
                {
                    store.Load();
                }
                catch (InvalidDataException)
                {
                    rejectedCorruption = true;
                }
                Assert(rejectedCorruption, "A corrupt startup activation policy was accepted.");

                store.Clear();
                Assert(!File.Exists(store.PolicyPath)
                    && !File.Exists(store.PolicyPath + ".tmp")
                    && !File.Exists(store.PolicyPath + ".bak"),
                    "Clearing startup activation left policy files behind.");
            }
            finally
            {
                foreach (var file in Directory.GetFiles(directory)) File.Delete(file);
                if (Directory.Exists(directory)) Directory.Delete(directory, false);
            }
        }

        private static void TestStartupActivationDisableFailure()
        {
            var windowsEnvironment = CreateTestWindowsEnvironment();
            var store = new ThrowingStartupActivationPolicyStore(
                CreateTestStartupPolicy(windowsEnvironment, true));
            var runStore = new MemoryRunValueStore();
            runStore.Write(
                AutostartService.ValueName,
                @"""C:\Apps\HDRCalibrate.exe"" --tray --startup");
            var autostartService = new AutostartService(
                runStore,
                @"C:\Apps\HDRCalibrate.exe");
            var viewModel = new MainViewModel(
                autostartService,
                store,
                new MutableWindowsEnvironmentIdentityProvider(windowsEnvironment));
            Assert(viewModel.IsStartupActivationEnabled,
                "The enabled startup activation was not loaded before the failure test.");
            Assert(viewModel.IsAutostartEnabled,
                "The Windows autostart fallback was not enabled before the failure test.");

            viewModel.ToggleStartupActivation();

            Assert(store.SaveAttempts == 2 && store.ClearAttempts == 1,
                "A failed disable did not try both the persisted false value and fail-closed removal.");
            Assert(viewModel.IsStartupActivationEnabled,
                "A failed persistent disable was displayed as successfully disabled.");
            Assert(!viewModel.IsAutostartEnabled && !autostartService.IsEnabled(),
                "A policy that could not be disabled or removed left Windows autostart enabled.");
            Assert(viewModel.IsError
                && viewModel.StatusMessage.StartsWith(
                    "Startaktivierung konnte nicht geändert werden",
                    StringComparison.Ordinal),
                "A failed persistent disable was not kept visible as an error.");

            viewModel.RefreshStartupActivationState();
            Assert(viewModel.IsStartupActivationEnabled && viewModel.IsError,
                "Refreshing after a failed disable hid the persisted enabled state or its error.");
        }

        private static void TestWindowsEnvironmentIdentity()
        {
            var original = CreateTestWindowsEnvironment();
            var same = original.Clone();
            original.Validate();
            Assert(!ReferenceEquals(original, same) && original.Matches(same) && same.Matches(original),
                "A copied Windows identity did not represent exactly the same environment.");
            Assert(!original.Matches(null), "A missing Windows environment matched a complete one.");
            same.DwmExecutableSha256 = same.DwmExecutableSha256.ToLowerInvariant();
            same.DwmCoreSha256 = same.DwmCoreSha256.ToLowerInvariant();
            Assert(original.Matches(same), "Hash letter casing changed the Windows environment identity.");

            foreach (var change in WindowsEnvironmentChanges())
            {
                var changed = original.Clone();
                change.Value(changed);
                changed.Validate();
                Assert(!original.Matches(changed) && !changed.Matches(original),
                    "Windows identity ignored a change to " + change.Key + ".");
            }
            foreach (var invalidate in InvalidWindowsEnvironmentChanges())
            {
                var invalid = original.Clone();
                invalidate.Value(invalid);
                AssertInvalidData(invalid.Validate,
                    "Malformed Windows identity accepted: " + invalidate.Key + ".");
                Assert(!original.Matches(invalid) && !invalid.Matches(invalid),
                    "Malformed Windows identities matched each other: " + invalidate.Key + ".");
            }
            AssertInvalidData(new WindowsEnvironmentIdentity().Validate,
                "An absent Windows identity serialized as default values was accepted.");
        }

        private static void TestStartupWindowsUpdateMatrix()
        {
            var environment = CreateTestWindowsEnvironment();
            var policy = CreateTestStartupPolicy(environment, true);
            var provider = new MutableWindowsEnvironmentIdentityProvider(environment);
            Assert(EvaluateTestStartupPolicy(policy, provider) == StartupActivationDecision.Ready,
                "An unchanged approved Windows environment could not activate at startup.");
            Assert(CanEnableTestStartupPolicy(policy, provider),
                "An unchanged tested and applied Windows environment could not be explicitly enabled.");

            foreach (var change in WindowsEnvironmentChanges())
            {
                var changed = environment.Clone();
                change.Value(changed);
                provider.Current = changed;
                Assert(!StartupActivationPolicy.IsValidForCurrentBuild(
                    policy, policy.AppVersion, policy.HelperVersion, provider),
                    "Startup policy validation ignored an updated " + change.Key + ".");
                Assert(EvaluateTestStartupPolicy(policy, provider) == StartupActivationDecision.ApprovalInvalid,
                    "A Windows update could reuse a startup approval: " + change.Key + ".");
                Assert(EvaluateTestStartupPolicy(policy, provider, true) == StartupActivationDecision.ApprovalInvalid,
                    "An existing active-state marker bypassed the Windows update check: " + change.Key + ".");
                Assert(!CanEnableTestStartupPolicy(policy, provider),
                    "An old test could be re-enabled after a Windows update: " + change.Key + ".");
            }
        }

        private static void TestWindowsEnvironmentGuard()
        {
            var environment = CreateTestWindowsEnvironment();
            var provider = new MutableWindowsEnvironmentIdentityProvider(environment.Clone());
            WindowsEnvironmentGuard.RequireCurrent(environment, provider);
            Assert(provider.CaptureAttempts == 1,
                "The Windows side-effect guard did not check the current environment.");
            var capturesBeforeInvalidRequest = provider.CaptureAttempts;
            AssertInvalidData(() => WindowsEnvironmentGuard.RequireCurrent(null, provider),
                "A missing expected Windows identity was accepted by the side-effect guard.");
            AssertInvalidData(() => WindowsEnvironmentGuard.RequireCurrent(new WindowsEnvironmentIdentity(), provider),
                "A malformed expected Windows identity was accepted by the side-effect guard.");
            Assert(provider.CaptureAttempts == capturesBeforeInvalidRequest,
                "Malformed Windows approval evidence was not rejected before reading the environment.");
            foreach (var change in WindowsEnvironmentChanges())
            {
                provider.Current = environment.Clone();
                change.Value(provider.Current);
                AssertInvalidData(() => WindowsEnvironmentGuard.RequireCurrent(environment, provider),
                    "The immediate pre-operation guard ignored an updated " + change.Key + ".");
            }
            provider.Current = null;
            AssertInvalidData(() => WindowsEnvironmentGuard.RequireCurrent(environment, provider),
                "A missing current Windows identity passed the immediate pre-operation guard.");
            provider.Current = new WindowsEnvironmentIdentity();
            AssertInvalidData(() => WindowsEnvironmentGuard.RequireCurrent(environment, provider),
                "An invalid current Windows identity passed the immediate pre-operation guard.");
            provider.CaptureError = new InvalidDataException("Simulierter Erfassungsfehler vor dem Helferstart");
            AssertInvalidData(() => WindowsEnvironmentGuard.RequireCurrent(environment, provider),
                "A failed identity capture passed the immediate pre-operation guard.");
        }

        private static void TestSupervisedApplyRequiresWindowsEnvironment()
        {
            var callbackInvoked = false;
            Action<DwmPatchResponse> callback = response => callbackInvoked = true;
            // Null expected identities fail synchronously before manifest inspection,
            // process creation, elevation, DWM restart, or an activation callback.
            AssertInvalidData(() => new DwmPatchService().ApplySupervised(
                CreateTestStartupSettings(), callback, null),
                "The application accepted a supervised apply with no approved Windows identity.");
            AssertInvalidData(() => new DwmPatchEngine().ApplySupervisedPersistent(
                CreateTestStartupSettings(), callback, null),
                "The privileged engine accepted a supervised apply with no approved Windows identity.");
            Assert(!callbackInvoked, "Missing Windows approval evidence reached an activation callback.");
        }

        private static void TestWindowsEnvironmentRequestRoundTrip()
        {
            var environment = CreateTestWindowsEnvironment();
            var request = new DwmPatchRequest
            {
                Command = DwmPatchCommand.SupervisedApply,
                CorrelationToken = "windows-environment-roundtrip-test",
                Settings = CreateTestStartupSettings(),
                ExpectedWindowsEnvironment = environment,
                StartupApproval = new StartupApprovalFileProof
                {
                    PolicyPath = @"C:\FakeStartupApprovalTest\dwm-startup-policy.xml",
                    Sha256 = new string('E', 64)
                }
            };
            var serializer = new System.Xml.Serialization.XmlSerializer(typeof(DwmPatchRequest));
            using (var writer = new StringWriter(CultureInfo.InvariantCulture))
            {
                serializer.Serialize(writer, request);
                using (var reader = new StringReader(writer.ToString()))
                {
                    var loaded = (DwmPatchRequest)serializer.Deserialize(reader);
                    Assert(loaded.Command == request.Command
                        && loaded.CorrelationToken == request.CorrelationToken
                        && loaded.ExpectedWindowsEnvironment != null
                        && loaded.ExpectedWindowsEnvironment.Matches(environment)
                        && loaded.StartupApproval != null
                        && loaded.StartupApproval.PolicyPath == request.StartupApproval.PolicyPath
                        && loaded.StartupApproval.Sha256 == request.StartupApproval.Sha256,
                        "The DWM request lost its expected Windows identity or durable approval proof during XML transport.");
                    Assert(!ReferenceEquals(loaded.ExpectedWindowsEnvironment, environment),
                        "The request XML test did not materialize an independent Windows identity.");
                }
            }
            using (var reader = new StringReader("<DwmPatchRequest><Command>Apply</Command></DwmPatchRequest>"))
            {
                var legacy = (DwmPatchRequest)serializer.Deserialize(reader);
                Assert(legacy.ExpectedWindowsEnvironment == null,
                    "A legacy DWM request fabricated a current Windows approval identity.");
                AssertInvalidData(() => WindowsEnvironmentGuard.RequireCurrent(
                    legacy.ExpectedWindowsEnvironment, new MutableWindowsEnvironmentIdentityProvider(environment)),
                    "A legacy DWM request without Windows identity was automatically upgraded.");
            }
        }

        private static void TestStartupApprovalFileProof()
        {
            var directory = Path.Combine(Path.GetTempPath(), "HDRCalibrate_ApprovalFileProofTest_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            var store = new StartupActivationPolicyStore(directory);
            try
            {
                var policy = CreateTestStartupPolicy(CreateTestWindowsEnvironment(), true);
                store.Save(policy);
                var proof = StartupApprovalFileProof.Capture(store.PolicyPath);
                Assert(proof.PolicyPath == Path.GetFullPath(store.PolicyPath) && IsUppercaseSha256(proof.Sha256),
                    "Startup proof did not bind an absolute policy path to an exact SHA-256.");
                proof.RequireUnchanged();
                policy.Enabled = false;
                policy.ApprovalRevoked = true;
                store.Save(policy);
                AssertInvalidData(proof.RequireUnchanged,
                    "A policy revoked while activation was pending still passed the durable proof check.");

                var revokedProof = StartupApprovalFileProof.Capture(store.PolicyPath);
                var replacementPolicy = CreateTestStartupPolicy(CreateTestWindowsEnvironment(), false);
                store.Save(replacementPolicy);
                AssertInvalidData(revokedProof.RequireUnchanged,
                    "Replacing a policy while activation was pending was not detected.");
                var currentProof = StartupApprovalFileProof.Capture(store.PolicyPath);
                currentProof.RequireUnchanged();
                using (var lockedPolicy = new FileStream(store.PolicyPath, FileMode.Open, FileAccess.Read, FileShare.None))
                    AssertThrows<IOException>(currentProof.RequireUnchanged,
                        "An unreadable policy file was treated as unchanged.");
                store.Clear();
                AssertThrows<IOException>(currentProof.RequireUnchanged,
                    "A removed startup approval file was accepted by an in-flight activation.");

                File.WriteAllBytes(store.PolicyPath, new byte[0]);
                AssertInvalidData(() => StartupApprovalFileProof.Capture(store.PolicyPath),
                    "An empty startup approval file created a durable activation proof.");
                File.WriteAllBytes(store.PolicyPath, new byte[64 * 1024 + 1]);
                AssertInvalidData(() => StartupApprovalFileProof.Capture(store.PolicyPath),
                    "An excessive startup approval file created a durable activation proof.");
                foreach (var malformedProof in new[]
                {
                    new StartupApprovalFileProof(),
                    new StartupApprovalFileProof { PolicyPath = "relative-policy.xml", Sha256 = new string('A', 64) },
                    new StartupApprovalFileProof { PolicyPath = store.PolicyPath, Sha256 = new string('A', 63) },
                    new StartupApprovalFileProof { PolicyPath = store.PolicyPath, Sha256 = new string('Z', 64) }
                })
                    AssertInvalidData(malformedProof.RequireUnchanged,
                        "A malformed durable startup approval proof was accepted.");
            }
            finally
            {
                foreach (var file in Directory.GetFiles(directory)) File.Delete(file);
                if (Directory.Exists(directory)) Directory.Delete(directory, false);
            }
        }

        private static void TestStartupProofCaptureRequiresEnabledPolicy()
        {
            var directory = Path.Combine(Path.GetTempPath(), "HDRCalibrate_ApprovalCaptureTest_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            var store = new StartupActivationPolicyStore(directory);
            try
            {
                var environment = CreateTestWindowsEnvironment();
                var policy = CreateTestStartupPolicy(environment, true);
                store.Save(policy);
                var expected = store.Load();
                var provider = new MutableWindowsEnvironmentIdentityProvider(environment);
                var viewModel = CreateIsolatedViewModel(store, provider, CreateEnabledRunValueStore());
                var proof = CaptureStartupApprovalForTest(viewModel, expected);
                proof.RequireUnchanged();

                policy.Enabled = false;
                policy.ApprovalRevoked = true;
                store.Save(policy);
                AssertInvalidData(() => CaptureStartupApprovalForTest(viewModel, expected),
                    "A revocation on disk between approval evaluation and proof capture was accepted.");

                policy.Enabled = true;
                policy.ApprovalRevoked = false;
                policy.TestedUtc = expected.TestedUtc.AddTicks(1);
                store.Save(policy);
                AssertInvalidData(() => CaptureStartupApprovalForTest(viewModel, expected),
                    "Replacing the successful test between approval evaluation and proof capture was accepted.");

                store.Save(expected);
                provider.Current = environment.Clone();
                provider.Current.UpdateBuildRevision++;
                AssertInvalidData(() => CaptureStartupApprovalForTest(viewModel, expected),
                    "Windows changed after approval evaluation but proof capture still authorized activation.");

                var memoryStore = new MemoryStartupActivationPolicyStore();
                memoryStore.Save(expected);
                var memoryViewModel = CreateIsolatedViewModel(memoryStore,
                    new MutableWindowsEnvironmentIdentityProvider(environment), CreateEnabledRunValueStore());
                AssertInvalidData(() => CaptureStartupApprovalForTest(memoryViewModel, expected),
                    "A startup policy without durable file evidence authorized automatic activation.");
            }
            finally
            {
                foreach (var file in Directory.GetFiles(directory)) File.Delete(file);
                if (Directory.Exists(directory)) Directory.Delete(directory, false);
            }
        }

        private static void TestStartupInvalidWindowsIdentity()
        {
            var environment = CreateTestWindowsEnvironment();
            var provider = new MutableWindowsEnvironmentIdentityProvider(environment);
            var mutations = new Dictionary<string, Action<PersistedStartupActivationPolicy>>
            {
                ["legacy schema"] = policy => policy.SchemaVersion = 1,
                ["missing schema"] = policy => policy.SchemaVersion = 0,
                ["unknown future schema"] = policy => policy.SchemaVersion = int.MaxValue,
                ["missing Windows environment"] = policy => policy.WindowsEnvironment = null,
                ["empty Windows environment"] = policy => policy.WindowsEnvironment = new WindowsEnvironmentIdentity(),
                ["inconsistent DWM fingerprint"] = policy => policy.WindowsEnvironment.DwmCoreSha256 = new string('E', 64),
                ["enabled revoked approval"] = policy => policy.ApprovalRevoked = true
            };
            foreach (var invalid in InvalidWindowsEnvironmentChanges())
            {
                var invalidation = invalid.Value;
                mutations.Add(invalid.Key, policy => invalidation(policy.WindowsEnvironment));
            }
            foreach (var mutation in mutations)
            {
                var policy = CreateTestStartupPolicy(environment, true);
                mutation.Value(policy);
                AssertInvalidData(() => StartupActivationPolicy.ValidateStoredPolicy(policy, true),
                    "Invalid stored Windows approval was accepted: " + mutation.Key + ".");
                Assert(EvaluateTestStartupPolicy(policy, provider) == StartupActivationDecision.ApprovalInvalid,
                    "Invalid stored Windows approval could start: " + mutation.Key + ".");
                Assert(!CanEnableTestStartupPolicy(policy, provider),
                    "Invalid stored Windows approval could be explicitly enabled: " + mutation.Key + ".");
            }

            var xml = "<WindowsEnvironmentIdentity><OsBuildNumber>26100</OsBuildNumber>"
                + "<BuildLabEx>26100.1.amd64fre.ge_release.240331-1435</BuildLabEx>"
                + "<DwmExecutableSha256>" + environment.DwmExecutableSha256 + "</DwmExecutableSha256>"
                + "<DwmCoreSha256>" + environment.DwmCoreSha256 + "</DwmCoreSha256></WindowsEnvironmentIdentity>";
            using (var reader = new StringReader(xml))
            {
                var incomplete = (WindowsEnvironmentIdentity)new System.Xml.Serialization.XmlSerializer(
                    typeof(WindowsEnvironmentIdentity)).Deserialize(reader);
                Assert(incomplete.UpdateBuildRevision == -1,
                    "A missing persisted UBR was silently treated as a valid zero revision.");
                AssertInvalidData(incomplete.Validate, "A persisted Windows identity without UBR was accepted.");
            }
        }

        private static void TestStartupWindowsIdentityCaptureFailure()
        {
            var environment = CreateTestWindowsEnvironment();
            var policy = CreateTestStartupPolicy(environment, true);
            var provider = new MutableWindowsEnvironmentIdentityProvider(environment);
            foreach (var captureError in new Exception[]
            {
                new IOException("Simulierter unlesbarer DWM-Dateifingerabdruck"),
                new UnauthorizedAccessException("Simulierter verweigerter Windows-Buildzugriff"),
                new InvalidDataException("Simulierter wechselnder Windows-Build während der Erfassung")
            })
            {
                provider.CaptureError = captureError;
                Assert(EvaluateTestStartupPolicy(policy, provider) == StartupActivationDecision.ApprovalInvalid,
                    "A failed Windows identity capture did not block automatic activation.");
                Assert(!CanEnableTestStartupPolicy(policy, provider),
                    "A failed Windows identity capture allowed re-enabling the old approval.");

                var store = new MemoryStartupActivationPolicyStore();
                store.Save(CreateTestStartupPolicy(environment, true));
                var viewModel = CreateIsolatedViewModel(store, provider, CreateEnabledRunValueStore());
                AssertPolicyRevoked(store.Load(), "A Windows identity read failure did not revoke the persisted approval.");
                Assert(!viewModel.IsStartupActivationEnabled,
                    "The UI kept automatic activation enabled after identity capture failed.");
            }
            provider.CaptureError = null;
            provider.Current = null;
            Assert(EvaluateTestStartupPolicy(policy, provider) == StartupActivationDecision.ApprovalInvalid,
                "A null captured Windows identity did not fail closed.");
            provider.Current = new WindowsEnvironmentIdentity();
            Assert(!CanEnableTestStartupPolicy(policy, provider),
                "A malformed captured Windows identity was accepted.");
        }

        private static void TestTimedTestWindowsEnvironmentBinding()
        {
            var testedEnvironment = CreateTestWindowsEnvironment();
            var settings = CreateTestStartupSettings();
            var response = CreateSuccessfulTimedTestResponse(CreateTestStartupPreflight());
            var provider = new MutableWindowsEnvironmentIdentityProvider(testedEnvironment.Clone());
            var policy = StartupActivationPolicy.CreateFromSuccessfulTest(
                settings, response, "1.5.0.0", "1.5.0.0", false, testedEnvironment, provider);
            Assert(!policy.Enabled && !policy.ApprovalRevoked,
                "A successful test silently enabled startup or retained an old revocation.");
            Assert(!ReferenceEquals(policy.WindowsEnvironment, testedEnvironment),
                "The persisted test approval retained the mutable caller's Windows snapshot.");
            testedEnvironment.UpdateBuildRevision++;
            Assert(policy.WindowsEnvironment.UpdateBuildRevision != testedEnvironment.UpdateBuildRevision,
                "Changing the caller's snapshot altered the approved Windows environment.");
            testedEnvironment = CreateTestWindowsEnvironment();

            foreach (var change in WindowsEnvironmentChanges())
            {
                provider.Current = testedEnvironment.Clone();
                change.Value(provider.Current);
                AssertInvalidData(() => StartupActivationPolicy.CreateFromSuccessfulTest(
                    settings, response, "1.5.0.0", "1.5.0.0", true, testedEnvironment, provider),
                    "A Windows change during the supervised test was approved: " + change.Key + ".");
            }
            provider.Current = testedEnvironment;
            AssertInvalidData(() => StartupActivationPolicy.CreateFromSuccessfulTest(
                settings, response, "1.5.0.0", "1.5.0.0", false, null, provider),
                "A test without a pre-test Windows snapshot created a startup approval.");
            provider.Current = null;
            AssertInvalidData(() => StartupActivationPolicy.CreateFromSuccessfulTest(
                settings, response, "1.5.0.0", "1.5.0.0", false, testedEnvironment, provider),
                "A missing post-test Windows snapshot created a startup approval.");
        }

        private static void TestStartupWindowsUpdateRevocationPersistence()
        {
            var directory = Path.Combine(Path.GetTempPath(), "HDRCalibrate_UpdateRevocationTest_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                var environment = CreateTestWindowsEnvironment();
                var provider = new MutableWindowsEnvironmentIdentityProvider(environment);
                var store = new StartupActivationPolicyStore(directory);
                store.Save(CreateTestStartupPolicy(environment, true));
                var viewModel = CreateIsolatedViewModel(store, provider, CreateEnabledRunValueStore());
                Assert(viewModel.IsStartupActivationEnabled,
                    "The baseline valid startup approval was revoked before a Windows update occurred.");
                SetPrivateField(viewModel, "_lastTestedSettingsKey", "pre-update-test-proof");

                provider.Current = environment.Clone();
                provider.Current.UpdateBuildRevision++;
                viewModel.RefreshStartupActivationState();
                Assert(!viewModel.IsStartupActivationEnabled,
                    "The UI kept automatic activation enabled after the update revision changed.");
                AssertPolicyRevoked(store.Load(), "The Windows update revocation was not durably saved.");
                Assert(GetPrivateField(viewModel, "_lastTestedSettingsKey") == null,
                    "Windows update revocation retained the in-session successful test marker.");

                provider.Current = environment;
                var reloadedStore = new StartupActivationPolicyStore(directory);
                var restarted = CreateIsolatedViewModel(reloadedStore, provider, CreateEnabledRunValueStore());
                Assert(!restarted.IsStartupActivationEnabled && !restarted.CanToggleStartupActivation,
                    "Restarting after a Windows build rollback silently restored the old startup approval.");
                AssertPolicyRevoked(reloadedStore.Load(),
                    "Returning to the original Windows build discarded the persisted revocation.");
                Assert(!CanEnableTestStartupPolicy(reloadedStore.Load(), provider),
                    "Returning to the original Windows build made the revoked test reusable.");

                // The initialization task is completed without discovering displays or starting
                // a helper. A revoked startup must return before any activation can be attempted.
                SetPrivateField(restarted, "_initializationTask", System.Threading.Tasks.Task.CompletedTask);
                var result = restarted.TryActivateAtWindowsStartupAsync(true).GetAwaiter().GetResult();
                Assert(!result.Attempted && result.Decision != StartupActivationDecision.Ready,
                    "A revoked startup approval reached the helper activation branch.");
            }
            finally
            {
                foreach (var file in Directory.GetFiles(directory)) File.Delete(file);
                if (Directory.Exists(directory)) Directory.Delete(directory, false);
            }
        }

        private static void TestDisabledStartupWindowsUpdateRevocation()
        {
            var environment = CreateTestWindowsEnvironment();
            var changedEnvironment = environment.Clone();
            changedEnvironment.DwmExecutableSha256 = new string('C', 64);
            var store = new MemoryStartupActivationPolicyStore();
            store.Save(CreateTestStartupPolicy(environment, false));
            var provider = new MutableWindowsEnvironmentIdentityProvider(changedEnvironment);
            var viewModel = CreateIsolatedViewModel(store, provider, CreateEnabledRunValueStore());
            Assert(!viewModel.IsStartupActivationEnabled,
                "The update check enabled a previously disabled startup policy.");
            AssertPolicyRevoked(store.Load(),
                "A Windows update did not revoke a disabled but previously successful test approval.");
            provider.Current = environment;
            viewModel.RefreshStartupActivationState();
            Assert(!CanEnableTestStartupPolicy(store.Load(), provider),
                "A disabled pre-update test could be enabled after a Windows build rollback.");

            foreach (var legacyEnabled in new[] { false, true })
            {
                var legacy = CreateTestStartupPolicy(environment, legacyEnabled);
                legacy.SchemaVersion = 1;
                legacy.WindowsEnvironment = null;
                store.Save(legacy);
                CreateIsolatedViewModel(store, provider, CreateEnabledRunValueStore());
                AssertPolicyRevoked(store.Load(),
                    "A legacy approval without Windows identity survived loading; enabled=" + legacyEnabled + ".");
            }
        }

        private static void TestStartupWindowsUpdateRevocationFailures()
        {
            var environment = CreateTestWindowsEnvironment();
            var changed = environment.Clone();
            changed.BuildLabEx += ".updated";
            var provider = new MutableWindowsEnvironmentIdentityProvider(changed);
            var clearFallbackStore = new FaultingStartupActivationPolicyStore(
                CreateTestStartupPolicy(environment, true), true, false);
            var clearedViewModel = CreateIsolatedViewModel(clearFallbackStore, provider, CreateEnabledRunValueStore());
            Assert(clearFallbackStore.SaveAttempts > 0 && clearFallbackStore.ClearAttempts > 0,
                "A failed durable revocation did not attempt fail-closed policy removal.");
            Assert(clearFallbackStore.Load() == null && !clearedViewModel.IsStartupActivationEnabled,
                "Successful policy-removal fallback left the old startup approval enabled.");

            var failedStore = new FaultingStartupActivationPolicyStore(
                CreateTestStartupPolicy(environment, true), true, true);
            var runStore = CreateEnabledRunValueStore();
            var blockedViewModel = CreateIsolatedViewModel(failedStore, provider, runStore);
            Assert(failedStore.SaveAttempts > 0 && failedStore.ClearAttempts > 0,
                "The revocation failure did not attempt both persistent fallback paths.");
            Assert(!blockedViewModel.IsAutostartEnabled && runStore.Read(AutostartService.ValueName) == null,
                "A Windows update with an unmodifiable policy left its Windows startup entry active.");
            Assert(!string.IsNullOrWhiteSpace(blockedViewModel.StartupActivationStatus),
                "The unrecoverable policy write failure was not visible in startup status.");
            SetPrivateField(blockedViewModel, "_initializationTask", System.Threading.Tasks.Task.CompletedTask);
            var result = blockedViewModel.TryActivateAtWindowsStartupAsync(true).GetAwaiter().GetResult();
            Assert(!result.Attempted && result.Decision != StartupActivationDecision.Ready,
                "A Windows update reached automatic activation after both policy persistence paths failed.");
        }

        private static void TestStartupWindowsUpdateReapproval()
        {
            var environment = CreateTestWindowsEnvironment();
            var oldPolicy = CreateTestStartupPolicy(environment, false);
            oldPolicy.ApprovalRevoked = true;
            var provider = new MutableWindowsEnvironmentIdentityProvider(environment);
            var previousCaptures = provider.CaptureAttempts;
            Assert(!StartupActivationPolicy.IsValidForCurrentBuild(
                oldPolicy, oldPolicy.AppVersion, oldPolicy.HelperVersion, provider),
                "An explicitly revoked test was reused on its original Windows environment.");
            Assert(provider.CaptureAttempts == previousCaptures,
                "A permanently revoked test unnecessarily tried to recapture Windows identity.");

            var updated = environment.Clone();
            updated.UpdateBuildRevision++;
            provider.Current = updated;
            var newPolicy = CreateTestStartupPolicy(updated, false);
            Assert(!newPolicy.Enabled && !newPolicy.ApprovalRevoked
                && newPolicy.WindowsEnvironment.Matches(updated),
                "A new successful test did not create a fresh, disabled approval for the new environment.");
            Assert(EvaluateTestStartupPolicy(newPolicy, provider) == StartupActivationDecision.Disabled,
                "A successful post-update test automatically enabled startup without explicit user action.");
            Assert(CanEnableTestStartupPolicy(newPolicy, provider),
                "A fresh successful test with exact active settings could not be explicitly enabled.");
            newPolicy.Enabled = true;
            Assert(EvaluateTestStartupPolicy(newPolicy, provider) == StartupActivationDecision.Ready,
                "Explicit activation of a fresh post-update approval remained blocked.");
            Assert(!oldPolicy.Enabled && oldPolicy.ApprovalRevoked,
                "The new test silently repaired or enabled the obsolete approval.");
        }

        private static void TestViewModelInitialization()
        {
            var viewModel = CreateIsolatedViewModel();
            viewModel.InitializeAsync().GetAwaiter().GetResult();
            Assert(viewModel.Displays.Count > 0, "View model found no active display.");
            Assert(viewModel.SelectedDisplay != null, "View model did not select a display.");
            Assert(viewModel.IsDwmCompatible, "View model did not expose the successful read-only DWM preflight.");
            Assert(viewModel.IsLivePatchBlocked == !DwmPatchSafety.LivePatchEnabled,
                "View model live-patch state differs from the safety gate.");
            if (viewModel.IsLivePatchBlocked)
            {
                Assert(!viewModel.CanApply, "Permanent Apply is enabled despite the staging safety block.");
                Assert(viewModel.CanTest == DwmPatchSafety.TimedTestEnabled,
                    "View model does not expose the supervised staging test correctly.");
            }
            Assert(!string.IsNullOrWhiteSpace(viewModel.DwmStatus), "View model has no DWM status.");
            Assert(viewModel.TestCommand != null, "View model has no five-second test command.");
            Assert(viewModel.ResetProfileCommand.CanExecute(null), "Emergency DWM reset is unavailable without a state marker.");
        }

        private static void TestStaleLegacyProfileRollback()
        {
            var directory = Path.Combine(Path.GetTempPath(), "HDRCalibrate_LegacyTest_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                var display = new DisplayInfo();
                SetInternalProperty(display, nameof(DisplayInfo.FriendlyName), "Nicht vorhandener Testmonitor");
                SetInternalProperty(display, nameof(DisplayInfo.AdapterId), new HDRCalibrate.Native.Luid
                {
                    LowPart = 0xFA17FA17,
                    HighPart = unchecked((int)0xFA17FA17)
                });
                SetInternalProperty(display, nameof(DisplayInfo.SourceId), uint.MaxValue - 1);
                SetInternalProperty(display, nameof(DisplayInfo.TargetId), uint.MaxValue);
                SetInternalProperty(display, nameof(DisplayInfo.ActiveProfileName), null);

                var store = new ProfileStateStore(directory);
                store.Upsert(new PersistedDisplayState
                {
                    DisplayKey = display.Key,
                    OriginalProfileName = null,
                    LastAppliedProfileName = "HDRCalibrate_StaleRegressionTest.icm",
                    Settings = new CalibrationSettings()
                });

                new ProfileService(store).Reset(display);
                Assert(store.Get(display.Key) == null, "A stale legacy profile marker still blocks rollback.");
            }
            finally
            {
                foreach (var name in new[] { "state.xml", "state.xml.bak", "state.xml.tmp" })
                {
                    var path = Path.Combine(directory, name);
                    if (File.Exists(path)) File.Delete(path);
                }
                if (Directory.Exists(directory)) Directory.Delete(directory, false);
            }
        }

        private static MainViewModel CreateIsolatedViewModel(
            IStartupActivationPolicyStore policyStore = null,
            IWindowsEnvironmentIdentityProvider identityProvider = null,
            IRunValueStore runValueStore = null,
            Func<TimeSpan> restartCooldownRemainingProvider = null)
        {
            return new MainViewModel(
                new AutostartService(runValueStore ?? new MemoryRunValueStore(), @"C:\Apps\HDRCalibrate.exe"),
                policyStore ?? new MemoryStartupActivationPolicyStore(),
                identityProvider ?? new MutableWindowsEnvironmentIdentityProvider(CreateTestWindowsEnvironment()),
                restartCooldownRemainingProvider ?? (() => TimeSpan.Zero));
        }

        private static MainViewModel CreateCooldownViewModel(MemoryStartupActivationPolicyStore store,
            WindowsEnvironmentIdentity environment, Func<TimeSpan> remaining)
        {
            store.Save(CreateTestStartupPolicy(environment, false));
            var viewModel = CreateIsolatedViewModel(store,
                new MutableWindowsEnvironmentIdentityProvider(environment), null, remaining);
            viewModel.Gamma = 2.4;
            viewModel.ApplySdrGammaCorrection = true;
            viewModel.BrightnessPercent = 0;
            var display = new DisplayInfo();
            SetInternalProperty(display, nameof(DisplayInfo.HdrActive), true);
            SetInternalProperty(display, nameof(DisplayInfo.AdvancedColorLimitedByPolicy), false);
            SetPrivateField(viewModel, "_selectedDisplay", display);
            SetPrivateField(viewModel, "_preflight", CreateTestStartupPreflight());
            SetPrivateField(viewModel, "_lastTestedSettingsKey",
                CalibrationSettingsIdentity.Compute(CreateTestStartupSettings()));
            SetPrivateField(viewModel, "_lastTestedWindowsEnvironment", environment.Clone());
            return viewModel;
        }

        private static void TestApplyCooldownCountdown()
        {
            var remaining = TimeSpan.FromMilliseconds(95.7647);
            var environment = CreateTestWindowsEnvironment();
            var store = new MemoryStartupActivationPolicyStore();
            var viewModel = CreateCooldownViewModel(store, environment, () => remaining);
            Assert(viewModel.IsCurrentSettingsTested && !viewModel.CanApply && !viewModel.CanTest,
                "A successful test was lost or a restart was offered during the guard.");
            Assert(viewModel.ApplyButtonText == "Warten (1 s)", "Fractional remaining time was not rounded up.");
            var apply = typeof(MainViewModel).GetMethod("ApplyAsync",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            // Directly invoking the command method must return before any dialog,
            // profile change, helper creation or state persistence.
            ((System.Threading.Tasks.Task)apply.Invoke(viewModel, null)).GetAwaiter().GetResult();
            Assert(viewModel.IsCurrentSettingsTested && !store.Load().ApprovalRevoked,
                "Blocked Apply revoked the successful test.");
            var commandNotifications = 0;
            viewModel.ApplyCommand.CanExecuteChanged += (sender, args) => commandNotifications++;
            remaining = TimeSpan.Zero;
            viewModel.RefreshRestartCooldown();
            Assert(viewModel.CanApply && viewModel.ApplyCommand.CanExecute(null)
                && viewModel.ApplyButtonText == "Anwenden" && commandNotifications > 0,
                "Apply did not become available after the guard expired.");
            Assert(viewModel.IsCurrentSettingsTested && !store.Load().Enabled && !store.Load().ApprovalRevoked,
                "Countdown expiry revoked the test or silently enabled startup.");
        }

        private static void TestApplyCooldownFailureKeepsProof()
        {
            var environment = CreateTestWindowsEnvironment();
            var store = new MemoryStartupActivationPolicyStore();
            var viewModel = CreateCooldownViewModel(store, environment, () => TimeSpan.FromMilliseconds(96));
            var handleFailure = typeof(MainViewModel).GetMethod("HandleApplyFailure",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            handleFailure.Invoke(viewModel, new object[] { new DwmRestartCooldownException(TimeSpan.FromMilliseconds(96)) });
            Assert(viewModel.IsCurrentSettingsTested && !store.Load().ApprovalRevoked && !viewModel.IsError,
                "An early cooldown exception revoked the successful test.");
            Assert(((WindowsEnvironmentIdentity)GetPrivateField(viewModel, "_lastTestedWindowsEnvironment")).Matches(environment),
                "Cooldown rejection lost the exact tested Windows identity.");
            handleFailure.Invoke(viewModel, new object[] { new InvalidOperationException("Synthetic actual Apply failure") });
            Assert(!viewModel.IsCurrentSettingsTested && store.Load().ApprovalRevoked && viewModel.IsError,
                "An actual Apply failure stopped revoking unsafe proof.");
        }

        private static void TestApplyCooldownReadFailure()
        {
            var fail = true;
            var environment = CreateTestWindowsEnvironment();
            var store = new MemoryStartupActivationPolicyStore();
            var viewModel = CreateCooldownViewModel(store, environment, () =>
            {
                if (fail) throw new IOException("Synthetic unreadable guard");
                return TimeSpan.Zero;
            });
            Assert(!viewModel.CanApply && !viewModel.CanTest && viewModel.IsRestartCooldownActive,
                "An unreadable restart guard allowed a command.");
            Assert(viewModel.RestartCooldownText.Contains("Synthetic unreadable guard"),
                "Unreadable guard failure was hidden.");
            fail = false;
            viewModel.RefreshRestartCooldown();
            Assert(viewModel.CanApply && viewModel.IsCurrentSettingsTested && !store.Load().ApprovalRevoked,
                "Read-only guard recovery lost the test or left Apply blocked.");
        }

        private static void TestStartupActivationRestartGuard()
        {
            var directory = Path.Combine(Path.GetTempPath(), "HDRCalibrate_StartupGuard_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(directory);
            try
            {
                var environment = CreateTestWindowsEnvironment();
                var store = new StartupActivationPolicyStore(directory);
                store.Save(CreateTestStartupPolicy(environment, true));
                var remainingCalls = 0;
                var guard = TimeSpan.FromMilliseconds(300);
                var viewModel = CreateIsolatedViewModel(store, new MutableWindowsEnvironmentIdentityProvider(environment),
                    CreateEnabledRunValueStore(), () => { remainingCalls++; return guard; });
                var display = new DisplayInfo();
                SetInternalProperty(display, nameof(DisplayInfo.HdrActive), true);
                SetInternalProperty(display, nameof(DisplayInfo.AdvancedColorLimitedByPolicy), false);
                viewModel.Displays.Add(display);
                SetPrivateField(viewModel, "_selectedDisplay", display);
                SetPrivateField(viewModel, "_initializationTask", System.Threading.Tasks.Task.CompletedTask);
                SetPrivateField(viewModel, "_preflightFor",
                    new Func<CalibrationSettings, DwmPatchResponse>(settings => CreateTestStartupPreflight()));
                SetPrivateField(viewModel, "_cleanupLegacyProfiles",
                    new Func<LegacyProfileCleanupResult>(() => new LegacyProfileCleanupResult(0, null)));
                var applyCalls = 0;
                var appliedAfter = TimeSpan.Zero;
                var clock = System.Diagnostics.Stopwatch.StartNew();
                SetPrivateField(viewModel, "_applySupervised",
                    new Func<CalibrationSettings, Action<DwmPatchResponse>, WindowsEnvironmentIdentity, StartupApprovalFileProof, DwmPatchResponse>(
                        (settings, persist, expected, proof) =>
                        {
                            applyCalls++;
                            appliedAfter = clock.Elapsed;
                            // A clock behind the marker still guards when the service checks.
                            throw new DwmRestartCooldownException(TimeSpan.FromSeconds(4));
                        }));
                var result = viewModel.TryActivateAtWindowsStartupAsync(true).GetAwaiter().GetResult();
                Assert(applyCalls == 1 && appliedAfter >= guard,
                    "Startup activation did not wait out the restart guard before the elevated apply.");
                Assert(result.Decision == StartupActivationDecision.Ready && !result.Attempted && !result.Success
                    && result.Message.Contains("Startfreigabe bleibt erhalten"),
                    "A restart-guard rejection at startup was not reported as skipped.");
                var stored = store.Load();
                Assert(stored.Enabled && !stored.ApprovalRevoked && viewModel.IsStartupActivationEnabled && !viewModel.IsError,
                    "A restart-guard rejection at startup revoked the startup approval.");
            }
            finally
            {
                foreach (var file in Directory.GetFiles(directory)) File.Delete(file);
                Directory.Delete(directory, false);
            }
        }

        private static void TestResetShowsRestartGuard()
        {
            var remaining = TimeSpan.Zero;
            var viewModel = CreateCooldownViewModel(new MemoryStartupActivationPolicyStore(),
                CreateTestWindowsEnvironment(), () => remaining);
            // The failure path stays offline; the success path also clears the real DWM state.
            SetPrivateField(viewModel, "_resetForRecovery", new Func<DwmPatchResponse>(() =>
            {
                remaining = DwmRestartCooldown.Duration;
                throw new InvalidOperationException("Synthetic failure after the helper restarted DWM.");
            }));
            Assert(!viewModel.IsRestartCooldownActive, "The guard was active before the reset.");
            var method = typeof(MainViewModel).GetMethod("RunConfirmedResetAsync",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            ((System.Threading.Tasks.Task)method.Invoke(viewModel, null)).GetAwaiter().GetResult();
            Assert(viewModel.IsRestartCooldownActive && !viewModel.CanTest,
                "The restart guard of the emergency reset was not shown; Test stayed available.");
        }

        private static void TestElevationCancelKeepsProgramApproval()
        {
            var flags = System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic;
            Func<DwmPatchResponse> cancelled = () =>
                throw new DwmElevationCancelledException(new System.ComponentModel.Win32Exception(1223));
            foreach (var operation in new[] { "RunConfirmedApplyAsync", "RunConfirmedResetAsync", "RunConfirmedTimedTestAsync" })
            {
                var viewModel = CreateCooldownViewModel(new MemoryStartupActivationPolicyStore(),
                    CreateTestWindowsEnvironment(), () => TimeSpan.Zero);
                SetPrivateField(viewModel, "_cleanupLegacyProfiles",
                    new Func<LegacyProfileCleanupResult>(() => new LegacyProfileCleanupResult(0, null)));
                SetPrivateField(viewModel, "_applySupervised",
                    new Func<CalibrationSettings, Action<DwmPatchResponse>, WindowsEnvironmentIdentity, StartupApprovalFileProof, DwmPatchResponse>(
                        (settings, persist, expected, proof) => cancelled()));
                SetPrivateField(viewModel, "_resetDwm", cancelled);
                SetPrivateField(viewModel, "_resetForRecovery", cancelled);
                SetPrivateField(viewModel, "_runTimedTest", new Func<CalibrationSettings, DwmPatchResponse>(settings => cancelled()));
                var approval = ProgramGammaApprovalTests.CreateValidApprovalForTests();
                SetPrivateField(viewModel, "_programGammaApproval", approval);
                var method = typeof(MainViewModel).GetMethod(operation, flags);
                var arguments = method.GetParameters().Length == 0 ? null : new object[] { CreateTestStartupSettings() };
                ((System.Threading.Tasks.Task)method.Invoke(viewModel, arguments)).GetAwaiter().GetResult();
                Assert(ReferenceEquals(GetPrivateField(viewModel, "_programGammaApproval"), approval) && approval.IsStillValid(),
                    operation + ": a declined UAC prompt revoked the program gamma approval.");

                // A helper that ran and failed may have restarted DWM: the approval goes.
                Func<DwmPatchResponse> failed = () => throw new InvalidOperationException("Synthetic failure after the helper started.");
                SetPrivateField(viewModel, "_applySupervised",
                    new Func<CalibrationSettings, Action<DwmPatchResponse>, WindowsEnvironmentIdentity, StartupApprovalFileProof, DwmPatchResponse>(
                        (settings, persist, expected, proof) => failed()));
                SetPrivateField(viewModel, "_resetDwm", failed);
                SetPrivateField(viewModel, "_resetForRecovery", failed);
                SetPrivateField(viewModel, "_runTimedTest", new Func<CalibrationSettings, DwmPatchResponse>(settings => failed()));
                ((System.Threading.Tasks.Task)method.Invoke(viewModel, arguments)).GetAwaiter().GetResult();
                Assert(GetPrivateField(viewModel, "_programGammaApproval") == null && !approval.IsStillValid(),
                    operation + ": a failed DWM operation kept the program gamma approval.");
            }
        }

        private static void TestTimedTestElevationCancelKeepsApproval()
        {
            var environment = CreateTestWindowsEnvironment();
            var store = new MemoryStartupActivationPolicyStore();
            var viewModel = CreateCooldownViewModel(store, environment, () => TimeSpan.Zero);
            var policy = store.Load();
            policy.Enabled = true;
            store.Save(policy);
            viewModel.RefreshStartupActivationState();
            Assert(viewModel.IsStartupActivationEnabled, "The baseline startup approval is not enabled.");
            var runs = 0;
            SetPrivateField(viewModel, "_cleanupLegacyProfiles",
                new Func<LegacyProfileCleanupResult>(() => new LegacyProfileCleanupResult(0, null)));
            SetPrivateField(viewModel, "_runTimedTest", new Func<CalibrationSettings, DwmPatchResponse>(settings =>
            {
                runs++;
                throw new DwmElevationCancelledException(new System.ComponentModel.Win32Exception(1223));
            }));
            var run = typeof(MainViewModel).GetMethod("RunConfirmedTimedTestAsync",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            ((System.Threading.Tasks.Task)run.Invoke(viewModel, new object[] { CreateTestStartupSettings() })).GetAwaiter().GetResult();
            Assert(runs == 1, "The timed test seam was not used.");
            Assert(store.Load().Enabled && !store.Load().ApprovalRevoked && viewModel.IsStartupActivationEnabled,
                "A declined UAC prompt for a new test revoked the enabled startup approval.");
            Assert(viewModel.IsCurrentSettingsTested && !viewModel.IsError && !viewModel.IsBusy,
                "A declined UAC prompt for a new test discarded the previous test proof.");

            // A test that actually ran and failed still replaces both.
            SetPrivateField(viewModel, "_runTimedTest", new Func<CalibrationSettings, DwmPatchResponse>(settings =>
            {
                throw new InvalidOperationException("Synthetic failed test after the helper started.");
            }));
            ((System.Threading.Tasks.Task)run.Invoke(viewModel, new object[] { CreateTestStartupSettings() })).GetAwaiter().GetResult();
            Assert(store.Load().ApprovalRevoked && !store.Load().Enabled && !viewModel.IsCurrentSettingsTested && viewModel.IsError,
                "A failed test kept the previous approval.");
        }

        private static void TestApplyElevationCancelKeepsProof()
        {
            var environment = CreateTestWindowsEnvironment();
            var store = new MemoryStartupActivationPolicyStore();
            var viewModel = CreateCooldownViewModel(store, environment, () => TimeSpan.Zero);
            var handleFailure = typeof(MainViewModel).GetMethod("HandleApplyFailure",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            handleFailure.Invoke(viewModel, new object[]
            {
                new DwmElevationCancelledException(new System.ComponentModel.Win32Exception(1223))
            });
            Assert(viewModel.IsCurrentSettingsTested && viewModel.CanApply && !store.Load().ApprovalRevoked && !viewModel.IsError,
                "A declined UAC prompt revoked the successful test.");
            Assert(viewModel.StatusMessage.Contains("Der erfolgreiche Test bleibt gültig"),
                "The declined UAC prompt did not say that the test stays valid.");
            Assert(((WindowsEnvironmentIdentity)GetPrivateField(viewModel, "_lastTestedWindowsEnvironment")).Matches(environment),
                "A declined UAC prompt lost the tested Windows identity.");
        }

        private static void TestRevokedStartupStaysSilentAtLogon()
        {
            var environment = CreateTestWindowsEnvironment();
            // Disabled and revoked by an earlier Windows update: every autostart
            // passes --startup, but there is nothing the user expects to happen.
            var store = new MemoryStartupActivationPolicyStore();
            var policy = CreateTestStartupPolicy(environment, false);
            policy.ApprovalRevoked = true;
            store.Save(policy);
            var silent = CreateIsolatedViewModel(store, new MutableWindowsEnvironmentIdentityProvider(environment),
                CreateEnabledRunValueStore());
            SetPrivateField(silent, "_initializationTask", System.Threading.Tasks.Task.CompletedTask);
            var result = silent.TryActivateAtWindowsStartupAsync(true).GetAwaiter().GetResult();
            Assert(result.Decision == StartupActivationDecision.Disabled && result.Success && !result.Attempted
                && string.IsNullOrEmpty(result.Message) && !silent.IsError,
                "A long-revoked, disabled startup approval warned at logon.");

            // Enabled until this logon's Windows update: reported exactly here.
            var updatedStore = new MemoryStartupActivationPolicyStore();
            updatedStore.Save(CreateTestStartupPolicy(environment, true));
            var updated = environment.Clone();
            updated.UpdateBuildRevision++;
            var revokedNow = CreateIsolatedViewModel(updatedStore, new MutableWindowsEnvironmentIdentityProvider(updated),
                CreateEnabledRunValueStore());
            SetPrivateField(revokedNow, "_initializationTask", System.Threading.Tasks.Task.CompletedTask);
            var reported = revokedNow.TryActivateAtWindowsStartupAsync(true).GetAwaiter().GetResult();
            Assert(reported.Decision == StartupActivationDecision.ApprovalInvalid && !reported.Success && !reported.Attempted
                && !string.IsNullOrEmpty(reported.Message),
                "Revoking an enabled startup approval was not reported at logon.");
        }

        private static MemoryRunValueStore CreateEnabledRunValueStore()
        {
            var runStore = new MemoryRunValueStore();
            runStore.Write(AutostartService.ValueName, @"""C:\Apps\HDRCalibrate.exe"" --tray --startup");
            return runStore;
        }

        private static WindowsEnvironmentIdentity CreateTestWindowsEnvironment()
        {
            return new WindowsEnvironmentIdentity
            {
                OsBuildNumber = 26100,
                UpdateBuildRevision = 100,
                BuildLabEx = "26100.1.amd64fre.ge_release.240331-1435",
                DwmExecutableSha256 = new string('A', 64),
                DwmCoreSha256 = TestDwmCoreBuild.Sha256
            };
        }

        private static Dictionary<string, Action<WindowsEnvironmentIdentity>> WindowsEnvironmentChanges()
        {
            return new Dictionary<string, Action<WindowsEnvironmentIdentity>>
            {
                ["OS build"] = identity => identity.OsBuildNumber++,
                ["update revision (UBR)"] = identity => identity.UpdateBuildRevision++,
                ["BuildLabEx"] = identity => identity.BuildLabEx += ".updated",
                ["dwm.exe SHA-256"] = identity => identity.DwmExecutableSha256 = new string('C', 64),
                ["dwmcore.dll SHA-256"] = identity => identity.DwmCoreSha256 = new string('D', 64)
            };
        }

        private static Dictionary<string, Action<WindowsEnvironmentIdentity>> InvalidWindowsEnvironmentChanges()
        {
            return new Dictionary<string, Action<WindowsEnvironmentIdentity>>
            {
                ["zero OS build"] = identity => identity.OsBuildNumber = 0,
                ["negative OS build"] = identity => identity.OsBuildNumber = -1,
                ["missing update revision"] = identity => identity.UpdateBuildRevision = -1,
                ["missing BuildLabEx"] = identity => identity.BuildLabEx = null,
                ["blank BuildLabEx"] = identity => identity.BuildLabEx = " ",
                ["padded BuildLabEx"] = identity => identity.BuildLabEx += " ",
                ["control character in BuildLabEx"] = identity => identity.BuildLabEx += "\n",
                ["excessive BuildLabEx"] = identity => identity.BuildLabEx = new string('a', 257),
                ["missing executable hash"] = identity => identity.DwmExecutableSha256 = null,
                ["short executable hash"] = identity => identity.DwmExecutableSha256 = new string('A', 63),
                ["nonhex executable hash"] = identity => identity.DwmExecutableSha256 = new string('G', 64),
                ["missing DWM core hash"] = identity => identity.DwmCoreSha256 = null,
                ["long DWM core hash"] = identity => identity.DwmCoreSha256 = new string('D', 65),
                ["nonhex DWM core hash"] = identity => identity.DwmCoreSha256 = new string('Z', 64)
            };
        }

        private static CalibrationSettings CreateTestStartupSettings()
        {
            return new CalibrationSettings { Gamma = 2.4, ApplySdrGammaCorrection = true };
        }

        private static DwmPatchResponse CreateTestStartupPreflight()
        {
            return new DwmPatchResponse
            {
                Success = true,
                TimedTestAvailable = true,
                DwmCoreVersion = TestDwmCoreBuild.Version,
                PatchPlanFingerprint = new string('B', 64)
            };
        }

        private static PersistedStartupActivationPolicy CreateTestStartupPolicy(
            WindowsEnvironmentIdentity windowsEnvironment,
            bool enabled)
        {
            var helperPath = Path.Combine(Path.GetDirectoryName(typeof(MainViewModel).Assembly.Location),
                "HDRCalibrate.DwmHelper.exe");
            Assert(File.Exists(helperPath),
                "Windows update view-model tests require the built helper in the test output directory.");
            var helperVersion = System.Diagnostics.FileVersionInfo.GetVersionInfo(helperPath).FileVersion.Trim();
            return StartupActivationPolicy.CreateFromSuccessfulTest(
                CreateTestStartupSettings(),
                CreateSuccessfulTimedTestResponse(CreateTestStartupPreflight()),
                typeof(MainViewModel).Assembly.GetName().Version.ToString(),
                helperVersion,
                enabled,
                windowsEnvironment,
                new MutableWindowsEnvironmentIdentityProvider(windowsEnvironment));
        }

        private static PersistedDwmState CreateTestStartupActiveState(PersistedStartupActivationPolicy policy)
        {
            return new PersistedDwmState
            {
                WasApplied = true,
                DwmProcessId = 123,
                DwmStartTimeUtcTicks = 456,
                PatchPlanFingerprint = policy?.PatchPlanFingerprint,
                Settings = policy?.Settings?.Clone()
            };
        }

        private static StartupActivationDecision EvaluateTestStartupPolicy(
            PersistedStartupActivationPolicy policy,
            IWindowsEnvironmentIdentityProvider provider,
            bool isActiveStateCurrent = false)
        {
            return StartupActivationPolicy.Evaluate(
                policy, true, policy?.AppVersion, policy?.HelperVersion,
                CreateTestStartupPreflight(), policy?.SettingsFingerprint,
                true, false, CreateTestStartupActiveState(policy), isActiveStateCurrent, provider);
        }

        private static bool CanEnableTestStartupPolicy(
            PersistedStartupActivationPolicy policy,
            IWindowsEnvironmentIdentityProvider provider)
        {
            return StartupActivationPolicy.CanEnable(
                policy, policy?.AppVersion, policy?.HelperVersion,
                CreateTestStartupPreflight(), policy?.SettingsFingerprint,
                CreateTestStartupActiveState(policy), true, provider);
        }

        private static void AssertPolicyRevoked(PersistedStartupActivationPolicy policy, string message)
        {
            Assert(policy == null || (!policy.Enabled && policy.ApprovalRevoked), message);
        }

        private static void SetPrivateField(object instance, string fieldName, object value)
        {
            var field = instance.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (field == null) throw new InvalidOperationException("Missing field " + fieldName + ".");
            field.SetValue(instance, value);
        }

        private static object GetPrivateField(object instance, string fieldName)
        {
            var field = instance.GetType().GetField(fieldName,
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (field == null) throw new InvalidOperationException("Missing field " + fieldName + ".");
            return field.GetValue(instance);
        }

        private static StartupApprovalFileProof CaptureStartupApprovalForTest(
            MainViewModel viewModel, PersistedStartupActivationPolicy expected)
        {
            var method = typeof(MainViewModel).GetMethod("CaptureStartupApprovalFile",
                System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic);
            if (method == null) throw new InvalidOperationException("Missing startup approval proof capture method.");
            try
            {
                return (StartupApprovalFileProof)method.Invoke(viewModel, new object[] { expected });
            }
            catch (System.Reflection.TargetInvocationException exception)
                when (exception.InnerException is InvalidDataException)
            {
                throw (InvalidDataException)exception.InnerException;
            }
        }

        private static DwmPatchResponse CreateSuccessfulTimedTestResponse(DwmPatchResponse preflight)
        {
            var activated = DateTime.UtcNow.AddMilliseconds(-5100).Ticks;
            return new DwmPatchResponse
            {
                Success = true,
                WatchdogArmed = true,
                DwmProcessId = 101,
                DwmStartTimeUtcTicks = DateTime.UtcNow.AddMinutes(-1).Ticks,
                TestedDwmProcessId = 100,
                PatchActivatedUtcTicks = activated,
                WatchdogResetUtcTicks = activated + TimeSpan.FromSeconds(5).Ticks,
                TestDurationMilliseconds = TimedDwmTestRunner.DurationMilliseconds,
                DwmCoreVersion = preflight.DwmCoreVersion,
                PatchPlanFingerprint = preflight.PatchPlanFingerprint
            };
        }

        private static void AssertStartupTestDuration(
            CalibrationSettings settings,
            DwmPatchResponse preflight,
            int durationMilliseconds,
            bool expectedAccepted)
        {
            var timedTest = CreateSuccessfulTimedTestResponse(preflight);
            timedTest.TestDurationMilliseconds = durationMilliseconds;
            var accepted = true;
            try
            {
                var windowsEnvironment = CreateTestWindowsEnvironment();
                StartupActivationPolicy.CreateFromSuccessfulTest(
                    settings, timedTest, "1.5.0.0", "1.5.0.0", false,
                    windowsEnvironment,
                    new MutableWindowsEnvironmentIdentityProvider(windowsEnvironment));
            }
            catch (InvalidDataException)
            {
                accepted = false;
            }
            Assert(accepted == expectedAccepted,
                "Startup test duration " + durationMilliseconds + " ms was "
                + (accepted ? "accepted" : "rejected") + " unexpectedly.");
        }

        private static DwmPatchResponse CreateSuccessfulSupervisedApplyResponse(string token)
        {
            return new DwmPatchResponse
            {
                Success = true,
                WatchdogArmed = true,
                CorrelationToken = token,
                DwmProcessId = 4242,
                DwmStartTimeUtcTicks = new DateTime(2026, 9, 4, 8, 0, 0, DateTimeKind.Utc).Ticks,
                DwmCoreVersion = TestDwmCoreBuild.Version,
                PatchActivatedUtcTicks = new DateTime(2026, 9, 4, 8, 0, 1, DateTimeKind.Utc).Ticks,
                PatchPlanFingerprint = new string('A', 64)
            };
        }

        private static DwmPatchResponse CopySupervisedApplyResponse(DwmPatchResponse source)
        {
            return new DwmPatchResponse
            {
                Success = source.Success,
                WatchdogArmed = source.WatchdogArmed,
                CommitAccepted = source.CommitAccepted,
                CorrelationToken = source.CorrelationToken,
                DwmProcessId = source.DwmProcessId,
                DwmStartTimeUtcTicks = source.DwmStartTimeUtcTicks,
                DwmCoreVersion = source.DwmCoreVersion,
                PatchActivatedUtcTicks = source.PatchActivatedUtcTicks,
                PatchPlanFingerprint = source.PatchPlanFingerprint,
                Message = source.Message
            };
        }

        private static void AssertInvalidData(Action action, string message)
        {
            var rejected = false;
            try
            {
                action();
            }
            catch (InvalidDataException)
            {
                rejected = true;
            }
            Assert(rejected, message);
        }

        private static void AssertThrows<TException>(Action action, string message) where TException : Exception
        {
            var rejected = false;
            try
            {
                action();
            }
            catch (TException)
            {
                rejected = true;
            }
            Assert(rejected, message);
        }

        private static DwmPatchResponse CopyPreflight(DwmPatchResponse source)
        {
            return new DwmPatchResponse
            {
                Success = source.Success,
                LivePatchBlocked = source.LivePatchBlocked,
                TimedTestAvailable = source.TimedTestAvailable,
                Message = source.Message,
                DwmCoreVersion = source.DwmCoreVersion,
                PatchedShaderCount = source.PatchedShaderCount,
                PatchedConstantVectorCount = source.PatchedConstantVectorCount,
                ChangedByteCount = source.ChangedByteCount,
                ModifiedPageCount = source.ModifiedPageCount,
                PatchPlanFingerprint = source.PatchPlanFingerprint
            };
        }

        private static bool IsUppercaseSha256(string value)
        {
            return !string.IsNullOrWhiteSpace(value)
                && value.Length == 64
                && value.All(character =>
                    (character >= '0' && character <= '9')
                    || (character >= 'A' && character <= 'F'));
        }

        private static byte[] MapPortableExecutableImage(byte[] fileImage)
        {
            if (fileImage == null || fileImage.Length < 0x40)
                throw new InvalidDataException("The PE file image is incomplete.");
            var peOffset = BitConverter.ToInt32(fileImage, 0x3C);
            if (peOffset < 0
                || peOffset > fileImage.Length - 24
                || BitConverter.ToUInt32(fileImage, peOffset) != 0x00004550)
                throw new InvalidDataException("The DWM module has no valid PE header.");

            var sectionCount = BitConverter.ToUInt16(fileImage, peOffset + 6);
            var optionalHeaderSize = BitConverter.ToUInt16(fileImage, peOffset + 20);
            var optionalHeaderOffset = peOffset + 24;
            if (optionalHeaderOffset > fileImage.Length - optionalHeaderSize
                || optionalHeaderSize < 64)
                throw new InvalidDataException("The DWM PE optional header is incomplete.");

            var sizeOfImage = checked((int)BitConverter.ToUInt32(fileImage, optionalHeaderOffset + 56));
            var sizeOfHeaders = checked((int)BitConverter.ToUInt32(fileImage, optionalHeaderOffset + 60));
            if (sizeOfImage <= 0 || sizeOfImage > 256 * 1024 * 1024
                || sizeOfHeaders <= 0 || sizeOfHeaders > fileImage.Length)
                throw new InvalidDataException("The DWM PE image dimensions are invalid.");

            var mappedImage = new byte[sizeOfImage];
            Buffer.BlockCopy(fileImage, 0, mappedImage, 0, Math.Min(sizeOfHeaders, mappedImage.Length));
            var sectionOffset = optionalHeaderOffset + optionalHeaderSize;
            for (var index = 0; index < sectionCount; index++)
            {
                var headerOffset = checked(sectionOffset + index * 40);
                if (headerOffset < 0 || headerOffset > fileImage.Length - 40)
                    throw new InvalidDataException("The DWM PE section table is incomplete.");
                var virtualAddress = checked((int)BitConverter.ToUInt32(fileImage, headerOffset + 12));
                var rawSize = checked((int)BitConverter.ToUInt32(fileImage, headerOffset + 16));
                var rawOffset = checked((int)BitConverter.ToUInt32(fileImage, headerOffset + 20));
                if (rawSize == 0) continue;
                if (virtualAddress < 0 || virtualAddress > mappedImage.Length - rawSize
                    || rawOffset < 0 || rawOffset > fileImage.Length - rawSize)
                    throw new InvalidDataException("A DWM PE section lies outside its image.");
                Buffer.BlockCopy(fileImage, rawOffset, mappedImage, virtualAddress, rawSize);
            }
            return mappedImage;
        }

        private static string ComputePatchPlanFingerprint(
            string dwmCoreSha256,
            byte[] modifiedImage,
            IEnumerable<DwmWriteRange> ranges)
        {
            var type = typeof(DwmPatchEngine).Assembly.GetType(
                "HDRCalibrate.Dwm.DwmPatchPlanFingerprint",
                true);
            var method = type.GetMethod(
                "Compute",
                System.Reflection.BindingFlags.Static
                | System.Reflection.BindingFlags.Public
                | System.Reflection.BindingFlags.NonPublic);
            if (method == null)
                throw new InvalidOperationException("The DWM patch-plan fingerprint method is unavailable.");
            return (string)method.Invoke(null, new object[] { dwmCoreSha256, modifiedImage, ranges });
        }

        private static void SetInternalProperty(object instance, string propertyName, object value)
        {
            var property = instance.GetType().GetProperty(propertyName);
            if (property == null) throw new InvalidOperationException("Missing property " + propertyName + ".");
            property.SetValue(instance, value, null);
        }

        private sealed class MutableWindowsEnvironmentIdentityProvider : IWindowsEnvironmentIdentityProvider
        {
            public MutableWindowsEnvironmentIdentityProvider(WindowsEnvironmentIdentity current)
            {
                Current = current;
            }

            public WindowsEnvironmentIdentity Current { get; set; }
            public Exception CaptureError { get; set; }
            public int CaptureAttempts { get; private set; }

            public WindowsEnvironmentIdentity Capture()
            {
                CaptureAttempts++;
                if (CaptureError != null) throw CaptureError;
                return Current?.Clone();
            }
        }

        private sealed class FaultingStartupActivationPolicyStore : IStartupActivationPolicyStore
        {
            private PersistedStartupActivationPolicy _policy;
            private readonly bool _failSave;
            private readonly bool _failClear;

            public FaultingStartupActivationPolicyStore(
                PersistedStartupActivationPolicy policy, bool failSave, bool failClear)
            {
                _policy = policy;
                _failSave = failSave;
                _failClear = failClear;
            }

            public int SaveAttempts { get; private set; }
            public int ClearAttempts { get; private set; }

            public PersistedStartupActivationPolicy Load()
            {
                return _policy;
            }

            public void Save(PersistedStartupActivationPolicy policy)
            {
                SaveAttempts++;
                if (_failSave) throw new IOException("Simulierter persistenter Widerrufs-Schreibfehler");
                _policy = policy;
            }

            public void Clear()
            {
                ClearAttempts++;
                if (_failClear) throw new IOException("Simulierter persistenter Widerrufs-Löschfehler");
                _policy = null;
            }
        }

        private sealed class MemoryRunValueStore : IRunValueStore
        {
            public string ValueName { get; private set; }
            public string Value { get; set; }

            public string Read(string valueName)
            {
                return string.Equals(ValueName, valueName, StringComparison.Ordinal) ? Value : null;
            }

            public void Write(string valueName, string value)
            {
                ValueName = valueName;
                Value = value;
            }

            public void Delete(string valueName)
            {
                if (!string.Equals(ValueName, valueName, StringComparison.Ordinal)) return;
                ValueName = null;
                Value = null;
            }
        }

        private sealed class ThrowingRunValueStore : IRunValueStore
        {
            public string Read(string valueName)
            {
                throw new InvalidOperationException("Testzugriff verweigert");
            }

            public void Write(string valueName, string value)
            {
                throw new InvalidOperationException("Testzugriff verweigert");
            }

            public void Delete(string valueName)
            {
                throw new InvalidOperationException("Testzugriff verweigert");
            }
        }

        private sealed class MemoryStartupActivationPolicyStore : IStartupActivationPolicyStore
        {
            public PersistedStartupActivationPolicy Policy { get; private set; }

            public PersistedStartupActivationPolicy Load()
            {
                return Policy;
            }

            public void Save(PersistedStartupActivationPolicy policy)
            {
                Policy = policy;
            }

            public void Clear()
            {
                Policy = null;
            }
        }

        private sealed class ThrowingStartupActivationPolicyStore : IStartupActivationPolicyStore
        {
            private readonly PersistedStartupActivationPolicy _policy;

            public ThrowingStartupActivationPolicyStore(PersistedStartupActivationPolicy policy)
            {
                _policy = policy;
            }

            public int SaveAttempts { get; private set; }
            public int ClearAttempts { get; private set; }

            public PersistedStartupActivationPolicy Load()
            {
                return _policy;
            }

            public void Save(PersistedStartupActivationPolicy policy)
            {
                SaveAttempts++;
                throw new IOException("Simulierter persistenter Schreibfehler");
            }

            public void Clear()
            {
                ClearAttempts++;
                throw new IOException("Simulierter persistenter Löschfehler");
            }
        }

        private static void AssertChunkBytesEqual(
            byte[] left,
            DxbcChunk leftChunk,
            byte[] right,
            DxbcChunk rightChunk,
            string message)
        {
            Assert(leftChunk != null && rightChunk != null && leftChunk.DataSize == rightChunk.DataSize, message);
            for (var index = 0; index < leftChunk.DataSize; index++)
                Assert(left[leftChunk.DataOffset + index] == right[rightChunk.DataOffset + index], message);
        }

        private static void Assert(bool condition, string message)
        {
            if (!condition) throw new InvalidOperationException(message);
        }

        private static void AssertClose(double expected, double actual, double tolerance, string message)
        {
            if (Math.Abs(expected - actual) > tolerance)
                throw new InvalidOperationException($"{message}: expected {expected}, actual {actual}, tolerance {tolerance}.");
        }
    }
}
