using Uplink.Navigation.Inputs;

/// <summary>v2.0.6+: the player's flight binds from actionmaps.xml, mixed into the ship's controls.</summary>
internal static class InputChecks
{
	public static void Run(Action<bool, string> Check)
	{
		Check(InputBind.Parse("js1_y") == new InputBind("js", 1, "y") && InputBind.Parse("kb1_lshift") == new InputBind("kb", 1, "lshift"), "inputs: binds are read");
		Check(InputBind.Parse("js1_ ") == null && InputBind.Parse("kb1_lalt+w") == null && InputBind.Parse("") == null, "inputs: unbound and combos are left out");

		string xml = """
<ActionMaps version="1" optionsVersion="2" rebindVersion="2" profileName="default">
 <ActionProfiles version="1" optionsVersion="2" rebindVersion="2" profileName="default">
  <options type="keyboard" instance="1" Product="Keyboard  {6F1D2B61-D5A0-11CF-BFC7-444553540000}"/>
  <options type="joystick" instance="1" Product=" VKBsim Gladiator EVO R    {0200231D-0000-0000-0000-504944564944}">
   <flight_move_pitch invert="1"/>
  </options>
  <options type="joystick" instance="2" Product=" VKBsim Gladiator EVO L    {3200231D-0000-0000-0000-504944564944}"/>
  <actionmap name="spaceship_movement">
   <action name="v_pitch"><rebind input="js1_y"/></action>
   <action name="v_yaw"><rebind input="js1_x"/></action>
   <action name="v_roll"><rebind input="js1_rotz"/></action>
   <action name="v_strafe_longitudinal"><rebind input="js2_y"/></action>
   <action name="v_strafe_lateral"><rebind input="js2_x"/></action>
   <action name="v_strafe_up"><rebind input="js2_button5"/></action>
   <action name="v_afterburner"><rebind input="js2_button1"/><rebind input="kb1_ "/></action>
  </actionmap>
 </ActionProfiles>
</ActionMaps>
""";
		var b = FlightBinds.Read(xml);
		Check(b.Map["pitch"].Axes.Count == 1 && b.Map["pitch"].Axes[0].Invert && !b.Map["yaw"].Axes[0].Invert, "inputs: axes and the game's invert setting");
		Check(b.Map["vertical"].Buttons.Any(x => x.Bind.ToString() == "js2_button5" && x.Way == 1) && b.Map["vertical"].Buttons.Any(x => x.Bind.ToString() == "kb1_space"), "inputs: buttons, and the usual keys still there");
		Check(!b.Boost.Buttons.Any(x => x.Bind.Device == "kb") && b.Boost.Buttons.Any(x => x.Bind.ToString() == "js2_button1"), "inputs: a keyboard bind cleared by the player isn't used");
		Check(FlightBinds.UsbIds(b.Sticks[1]) == (0x231D, 0x0200), "inputs: a stick's USB ids from the game's name for it");
		Check(b.Keys.All(k => GameKeys.Vk(k) != null) && b.Keys.Any(k => k.Input == "w"), "inputs: only bound keys are looked at, each known");

		var axes = new Dictionary<string, double> { ["js1_y"] = 0.5, ["js1_x"] = -0.02, ["js2_y"] = 1 };
		var keys = new HashSet<string> { "kb1_d", "kb1_space", "js2_button1" };
		var s = b.Mix(x => axes.TryGetValue(x.ToString(), out double v) ? v : x.Device == "js" ? 0 : null, x => keys.Contains(x.ToString()));
		Check(s.Pitch == -0.5 && s.Yaw == 0 && s.Longitudinal == 1 && s.Lateral == 1 && s.Vertical == 1 && s.Boost == 1 && s.Brake == 0, $"inputs: mixed (pitch inverted, deadzone, keys and buttons) {s}");
		var plain = FlightBinds.Read(null).Mix(_ => null, x => x.ToString() is "kb1_w" or "kb1_q");
		Check(plain.Longitudinal == 1 && plain.Roll == -1, "inputs: with no actionmaps.xml, the usual keys");
		var row = s.Row(1234);
		Check(row.Length == 9 && InputState.FromRow(row) == s, "inputs: stored with a run and read back");
	}
}
