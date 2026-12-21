using LevelEditorPlugin.Library;
using FrostySdk;
using System;
using System.Collections.Generic;

namespace LevelEditorPlugin.Entities
{
	[ExcludeGames(GW1 = true, GW2 = true)]
	[EntityBinding(DataType = "SwitchEnumEntityData")]
	public class SwitchEnumEntity : ImpliedEnumTypeLogicEntity
	{
		public new dynamic Data => data;
		public override string DisplayName => $"SwitchEnum";
		public override dynamic Realm => Data.Realm;
		public override IEnumerable<ConnectionDesc> Events
		{
			get
			{
				List<ConnectionDesc> outEvents = new List<ConnectionDesc>();
				string[] names = Enum.GetNames(enumType);

				for (int i = 0; i < Data.OutputEvents.Count; i++)
				{
					outEvents.Add(new ConnectionDesc() { Name = names[i], Direction = Direction.Out });
				}

				outEvents.Add(new ConnectionDesc("Default", Direction.Out));
				return outEvents;
			}
		}
		public override IEnumerable<ConnectionDesc> Properties
		{
			get => new List<ConnectionDesc>()
			{
				new ConnectionDesc("In", Direction.In)
			};
		}
		public override IEnumerable<string> HeaderRows
		{
			get => new List<string>()
			{
				enumType.Name
			};
		}

		public SwitchEnumEntity(dynamic inData, Entity inParent)
			: base((object)inData, inParent)
		{
		}
	}
}
